import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HouseStateModel } from './models/house-state.model';
import { UserModel } from './models/user.model';
import { LcdModel } from './models/lcd-model';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { HubConnectionBuilder } from '@microsoft/signalr';

@Component({
  selector: 'app-root',
  imports: [ReactiveFormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})


export class App {
  public portHttps:number = 44377;
  protected readonly title = signal('Maisonnette');
  protected  readonly = signal ('Maisonnette');

  private readonly  _httpClient  = inject(HttpClient);
  private readonly  _formBuilder = inject(FormBuilder);
  private readonly  _toastrService = inject(ToastrService);

  houseState? : HouseStateModel;
  user?:UserModel;
  lcd? : LcdModel ;


  houseStateForm= this._formBuilder.group({
    temperature:[null,[Validators.required,Validators.max(60),Validators.min(-100)]],   // contraintes pour la temperature
    humidity:[null,[Validators.required,Validators.max(100),Validators.min(0)]],        // contraintes pour l'humidité 
  });

  lcdForm=this._formBuilder.group({
    txtLcd1:[null,Validators.maxLength(16)],                                       // longueur maxi LCD ligne1
    txtLcd2:[null,Validators.maxLength(16)],                                       // longueur maxi LCD ligne2    
  });
  //----------------------------
  
  userForm=this._formBuilder.group({
    username:[null,[Validators.required,Validators.minLength(4),Validators.maxLength(30)]],
    password:[null,[Validators.required,Validators.minLength(4),Validators.maxLength(30)]]
  });

formControlName: any;
userName: any;
//----------------------------- Boolean pour conditionnement affichage champs Temp/Hum
affDetails = false;

get username() {
  return this.userForm.get('username');
}

get password() {
  return this.userForm.get('password');
}


 constructor() {
    this.loadData()
                }
// ==============================================================================
//                    loadData
// ==============================================================================  
loadData(){
  // a l'init 
    console.log(this.houseStateForm.valid);
        this._httpClient.get<HouseStateModel>('https://localhost:44377/api/housestate').subscribe(
          (result) => 
            {
              this.houseState=result;
            }
         );
         // a chaque modif de temp maj la temp 
         const hubConnection =
         new HubConnectionBuilder()
         .withUrl('https://localhost:44377/ws/house')
         .build();
         hubConnection.start().then(() =>{
          hubConnection.on('newState',(state) => this.houseState=state)
         })
}                
// ==============================================================================
//                    switchLight
// ==============================================================================             
  switchLight(){
    this._httpClient.post<void>('https://localhost:44377/api/housestate',null).subscribe(
      () =>{
        console.log("House State changed ! The Light is On!! i see :-)");
      }
    );
  }
  
// ==============================================================================
//                      getTemperature()
// ==============================================================================
  getTemperature(){
    this.affDetails = true;
    this._httpClient.get<void>('https://localhost:44377/api/housestate/Temperature').subscribe(
      () =>{
        console.log("House State changed ! Verify the Temperature!!!");
      }
    );
  }
// ==============================================================================
//                    LaunchFan
// ==============================================================================          
  LaunchFan(){
    this._httpClient.post<void>('https://localhost:44377/api/HouseState/Fan',null).subscribe(
      () =>{
        console.log("House State changed ! The Fan is activated :-)");
      }
    );
  }
// ==============================================================================
//                    SendMsg
// ==============================================================================           
  SendMsg(){
    this._httpClient.post<void>('https://localhost:44377/api/HouseState/Fan',null).subscribe(
      () =>{
        console.log("House State changed ! The Fan is activated :-)");
      }
    );
  }
// ==============================================================================
//                    saveData()
// ==============================================================================
saveData(){
  // si invalide on sort !!
  if(this.houseStateForm.invalid){
    return;
  }
  //----
  this._httpClient.post<void>('https://localhost:44377/api/housestate/AddState',this.houseStateForm.value).subscribe(
  {
    // en cas de succes
    next:() =>{
      console.log('BRAVO ! Enregistrement OK')
      this.loadData()
      this.houseStateForm.reset()
    },
    // en cas d'erreur
    error:(err)=>{console.error(err)}
  }
);
}

// ------------------------------------------------------------------------------
//                    Login()
// ------------------------------------------------------------------------------
login(){
    //----
  this._httpClient.post<void>('https://localhost:44377/api/user',this.userForm.value).subscribe(
  {
    // en cas de succes
    next:() =>{
      this._toastrService.success('Bienvenue')
      this.loadData()
      this.userForm.reset()
    },
    // en cas d'erreur
    error:(err)=>{
      {this._toastrService.error('Bad Request 😢')}
      // ============================== gestion erreurs username / password
      // gestion username
      // if(err.username && err.username.length ==0  ){this._toastrService.error('username empty 😢')}
      // if (err.username && err.username.length<4) {this._toastrService.error('username must have at least 4 caracteres 😢')} 
      // if (err.username && err.username.length>30) {this._toastrService.error('username must have less than 30 caracteres 😢') }
      // //--------- gestion password
      // if(err.password && err.password.length==0 ){this._toastrService.error('password empty 😢')}
      // if (err.password && err.password.length<4) {this._toastrService.error('password must have at least 4 caracteres 😢')} 
      // if (err.password && err.password.length>30){this._toastrService.error('password must have less than 30 caracteres 😢')}
      console.error(err)
    }
  }
);
}

// ------------------------------------------------------------------------------
//                    getFieldErrors
// ------------------------------------------------------------------------------
getFieldErrors(controlName: string): string[] {
  const control = this.userForm.get(controlName);
  if (!control || !control.errors || !(control.touched || control.dirty)) {
    return [];
  }

  const messages: string[] = [];

  if (control.hasError('required')) {
    messages.push(`${controlName} is required`);
  }
  if (control.hasError('minlength')) {
    const requiredLength = control.getError('minlength').requiredLength;
    messages.push(`${controlName} must be at least ${requiredLength} characters long`);
  }
  if (control.hasError('maxlength')) {
    const maxLength = control.getError('maxlength').requiredLength;
    messages.push(`${controlName} may have at most ${maxLength} characters`);
  }

  return messages;
}

}  // -------- fin de la classe
