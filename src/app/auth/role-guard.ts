import { Injectable } from "@angular/core";
import { ActivatedRouteSnapshot, CanActivate, Router } from "@angular/router";

@Injectable({
  providedIn: 'root'
})
export class RoleGuard implements CanActivate
{

  constructor(private router: Router) { }

  canActivate(route: ActivatedRouteSnapshot): boolean
  {

    const role = Number(localStorage.getItem('role'));
    const expectedRole = route.data['role'];

    if (!role)
    {
      this.router.navigate(['/login']);
      return false;
    }

    if (expectedRole && role !== expectedRole)
    {
      this.router.navigate(['/dashboard']);
      return false;
    }

    return true;
  }
}
