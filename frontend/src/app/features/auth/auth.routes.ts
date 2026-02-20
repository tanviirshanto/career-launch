import { Component } from '@angular/core';
import { Routes } from '@angular/router';
import { LoginComponent } from './login/login';
import { RegisterComponent } from './register/register';
import { RegisterCompanyComponent } from './register-company/register-company';

export const authRoutes: Routes = [
    { path: 'login', component: LoginComponent },
    { path: 'register', component: RegisterComponent },
    { path: 'register-company', component: RegisterCompanyComponent },
    { path: '', redirectTo: 'login', pathMatch: 'full' }
];
