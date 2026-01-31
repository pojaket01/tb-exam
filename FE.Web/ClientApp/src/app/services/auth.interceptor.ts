import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse
} from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { catchError, filter, take, switchMap } from 'rxjs/operators';
import { AuthenticationService } from '../client/services/authentication.service';
import { Router } from '@angular/router';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  private isRefreshing = false;
  private refreshTokenSubject: BehaviorSubject<any> = new BehaviorSubject<any>(null);

  constructor(
    private authService: AuthenticationService,
    private router: Router
  ) {}

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    // เพิ่ม Authorization header ถ้ามี token
    const token = localStorage.getItem('token');

    if (token) {
      request = this.addToken(request, token);
    }

    return next.handle(request).pipe(
      catchError(error => {
        if (error instanceof HttpErrorResponse && error.status === 401) {
          // ถ้า error 401 (Unauthorized) ให้ลอง refresh token
          return this.handle401Error(request, next);
        }
        return throwError(() => error);
      })
    );
  }

  private addToken(request: HttpRequest<any>, token: string) {
    return request.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  private handle401Error(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    if (!this.isRefreshing) {
      this.isRefreshing = true;
      this.refreshTokenSubject.next(null);

      const refreshToken = localStorage.getItem('refreshToken');

      if (refreshToken) {
        return this.authService.refreshToken().pipe(
          switchMap((response: any) => {
            this.isRefreshing = false;

            // เก็บ token ใหม่
            if (response && response.token) {
              localStorage.setItem('token', response.token);
              if (response.refreshToken) {
                localStorage.setItem('refreshToken', response.refreshToken);
              }
              this.refreshTokenSubject.next(response.token);

              // ลองส่ง request เดิมอีกครั้งด้วย token ใหม่
              return next.handle(this.addToken(request, response.token));
            }

            // ถ้าไม่มี token ให้ logout
            this.authService.userLogout();
            this.router.navigate(['/client/login']);
            return throwError(() => new Error('Failed to refresh token'));
          }),
          catchError((err) => {
            this.isRefreshing = false;

            // ถ้า refresh token ล้มเหลว ให้ logout
            this.authService.userLogout();
            this.router.navigate(['/client/login']);
            return throwError(() => err);
          })
        );
      } else {
        // ไม่มี refresh token ให้ logout
        this.isRefreshing = false;
        this.authService.userLogout();
        this.router.navigate(['/client/login']);
        return throwError(() => new Error('No refresh token available'));
      }
    } else {
      // ถ้ากำลัง refresh อยู่ ให้รอจนกว่าจะเสร็จ
      return this.refreshTokenSubject.pipe(
        filter(token => token != null),
        take(1),
        switchMap(token => {
          return next.handle(this.addToken(request, token));
        })
      );
    }
  }
}
