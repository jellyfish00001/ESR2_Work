import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { User } from 'oidc-client';
import { AuthService } from 'src/app/shared/service/sharedDataService/auth.service';
import { EnvironmentconfigService } from 'src/app/shared/service/sharedDataService/environmentconfig.service';

@Component({
  selector: 'app-callback',
  templateUrl: './callback.component.html',
  styleUrls: ['./callback.component.css']
})
export class CallbackComponent implements OnInit {

  constructor(private authService: AuthService,
    private router: Router,
    private EnvironmentconfigService: EnvironmentconfigService) { }

  ngOnInit() {
    this.authService.loginCallBack().subscribe((user: User) => {
      if (user) {
        localStorage.setItem(this.authService.userKey, user.toStorageString());
        // debugger;
        sessionStorage.setItem('user_idm_token', JSON.stringify(user));
        localStorage.setItem('user_idm_token', JSON.stringify(user));
        this.router.navigateByUrl(user.state as string);
      }
    });


    // const user: any = await this.authService.loginCallBack();
    // console.log('user', user);

    //   if (user) {
    //     console.log("user: ",user);
    //     localStorage.setItem('userName', user.profile.name as string);
    //     localStorage.setItem('userId', user.profile.sub);
    //     // window.location.href = '/#/home';
    //     console.log('user.state', user.state);

    //     if ((user.state as string)) {
    //       window.location.href = '/#/home';
    //     } else {
    //       window.location.href = user.state as string;
    //     }
    //   }
  }

}
