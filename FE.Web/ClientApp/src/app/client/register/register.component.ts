import { Component } from '@angular/core';
import { Router } from '@angular/router'
import { AuthenticationService } from '../services/authentication.service'

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  public registerPayload: {username:string; password: string; confirmPassword: string} = {username: '', password: '', confirmPassword: ''}
  public responsePayload: {status: number; resultData: any} = {status: 200, resultData: ''}

  public errorObj: Record<string, string> = {};

  constructor(private router: Router, private authenticationService: AuthenticationService) { }

  onSubmitRegister() {
    console.log('Register payload:', this.registerPayload);
    // ตัวอย่าง: ถ้า register สำเร็จ ให้ไปหน้า login
    this.authenticationService.registerUser(this.registerPayload).subscribe({
      next: (response) => {
        console.log('Register successful:', response);
        // สมมติว่า response มี token
        this.navigateTo('login');
      },
      error: (error) => {
        console.error('Register failed:', error);
        this.responsePayload = {status: error.status, resultData: error.error.errorList};
        this.errorObj = {};

        for (const key in error.error.errorList) {
          if (error.error.errorList.hasOwnProperty(key)) {
            this.errorObj[key] = error.error.errorList[key][0].message;
          }
        }
      }
    });
  }

  clearErrorObj(fieldName:string) {
    if (this.errorObj[fieldName]) {
      delete this.errorObj[fieldName];
    }
  }

  navigateTo(route: string) {
    this.router.navigate(["/client/"+route]);
  }
}
