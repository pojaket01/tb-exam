import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {

  constructor(private router: Router) { }

  canActivate(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot
  ): boolean {
    // ตรวจสอบว่า user login แล้วหรือยัง (ตรวจสอบจาก localStorage หรือ token)
    const token = localStorage.getItem('token');

    if (token) {
      // ถ้ามี token ให้เข้าได้
      return true;
    } else {
      // ถ้าไม่มี token ให้ redirect ไปหน้า login
      this.router.navigate(['/client/login']);
      return false;
    }
  }
}
