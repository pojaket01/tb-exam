import { Component, OnInit } from '@angular/core'
import { UserViewModel } from 'src/app/types/authentication'
import { AuthenticationService } from '../services/authentication.service'
import { Router } from '@angular/router'

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {
  public userData: UserViewModel = { username: 'unknow' }

  constructor(private authService: AuthenticationService, private router: Router) { }

  ngOnInit() {
    this.authService.getAuthUser().subscribe({
      next: (response) => {
        console.log('Get Auth User successful:', response)
        this.userData.username = response.resultData.username
      },
      error: (error) => {
        console.error('Get Auth User failed:', error)
      }
    })
  }

  onClickLogout() {
    this.authService.userLogout()
    this.navigateTo('login')
  }
  navigateTo(route: string) {
    this.router.navigate(["/client/"+route]);
  }
}
