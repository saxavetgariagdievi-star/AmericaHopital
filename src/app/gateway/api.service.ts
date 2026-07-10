import { Injectable } from "@angular/core";
import { environment } from "../core/environments/environment";
import { HttpClient, HttpParams } from "@angular/common/http";
import { Observable } from "rxjs";

@Injectable({
    providedIn: 'root'
})
export class ApiService
{
    private baseUrl = environment.apiUrl;

    constructor(private http: HttpClient) { }
    get<T>(url: string, options?: { params?: HttpParams, he?: HttpParams }): Observable<T>
    {
        return this.http.get<T>(`${this.baseUrl}/${url}`, options);
    }

    post<T>(url: string, body: any): Observable<T>
    {
        return this.http.post<T>(`${this.baseUrl}/${url}`, body);
    }
    put<T>(url: string, body: any): Observable<T>
    {
        return this.http.put<T>(`${this.baseUrl}/${url}`, body);
    }
    delete<T>(url: string): Observable<T>
    {
        return this.http.delete<T>(`${this.baseUrl}/${url}`);
    }
    patch<T>(endpoint: string, data: any): Observable<T>
    {
        return this.http.patch<T>(
            `${this.baseUrl}/${endpoint}`,
            data
        );
    }
    getAllDoctor()
    {
        return this.http.get("http://localhost:5031/api/Doctor");
    }

}
