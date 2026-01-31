import { Component } from '@angular/core'
import { Router } from '@angular/router'
import { AuthenticationService } from '../services/authentication.service'
import { MatSnackBar } from '@angular/material/snack-bar'
import * as _ from 'underscore'

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  public loginPayload: { username: string; password: string } = { username: '', password: '' }
  public responsePayload: { status: number; resultData: any } = { status: 200, resultData: '' }

  public errorObj: Record<string, string> = {};

  constructor(
    private router: Router,
    private authenticationService: AuthenticationService,
    private _snackBar: MatSnackBar
  ) {
  }

  onSubmitLogin() {
    console.log('Login payload:', this.loginPayload)
    // ตัวอย่าง: ถ้า login สำเร็จ ให้ไปหน้า home
    // this.navigateTo('/client/home');
    this.authenticationService.userLogin(this.loginPayload).subscribe({
      next: (response) => {
        console.log('Login successful:', response)
        // สมมติว่า response มี token
        localStorage.setItem('token', response.token)
        localStorage.setItem('refreshToken', response.refreshToken)
        this.navigateTo('home')
      },
      error: (error) => {
        console.error(error.error)
        this.responsePayload = { status: error.status, resultData: error.error.errorList }
        this.errorObj = {}

        if (error.error.errorMessage.length > 0 && _.isEmpty(error.error.errorList)) {
          this._snackBar.open(error.error.errorMessage[0], 'Close', { duration: 3000, verticalPosition: 'top' })
        }

        for (const key in error.error.errorList) {
          if (error.error.errorList.hasOwnProperty(key)) {
            this.errorObj[key] = error.error.errorList[key][0].message
          }
        }
      }
    })
  }

  clearErrorObj(fieldName: string) {
    if (this.errorObj[fieldName]) {
      delete this.errorObj[fieldName]
    }
  }

  navigateTo(route: string) {
    this.router.navigate(["/client/" + route])
  }
}
