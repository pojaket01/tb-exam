import { HttpClient } from '@angular/common/http'
import { Injectable } from '@angular/core'
import { Observable } from 'rxjs'
import { UserLoginViewModel, UserRegisterViewModel } from 'src/app/types/authentication'

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {

    private url: string = ''

    constructor(private http: HttpClient) {
        this.url = "https://localhost:7218/api/"+'Authentication/';
    }


    public registerUser(param: UserRegisterViewModel): Observable<any> {
        return this.http.post(this.url + 'Registration', param);
    }

    public userLogin(param: UserLoginViewModel): Observable<any> {
        return this.http.post<any>(this.url + 'Login', param);
    }

    public userLogout() {
      localStorage.removeItem('token');
      localStorage.removeItem('refreshToken');
    }

    public refreshToken(): Observable<any>  {
      // localstorage get refreshtoken
      const refreshToken = localStorage.getItem('refreshToken');
        return this.http.post<any>(this.url + 'RefreshToken', { refreshToken });
    }

    public getAuthUser(): Observable<any> {
        return this.http.get<any>(this.url + 'GetAuthUser');
    }
}
