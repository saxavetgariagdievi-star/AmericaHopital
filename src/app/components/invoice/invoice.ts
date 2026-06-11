import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { Invoice } from '../../models/invoice';
import { InvoiceService } from '../../gateway/invoice';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-invoice',
  imports: [CommonModule,FormsModule ],
  templateUrl: './invoice.html',
  styleUrl: './invoice.css',
})
export class InvoiceComponenet implements OnInit
{ 
  invoices: Invoice[] = [];
  selectedInvoice?: Invoice;
  constructor(private invoicesService: InvoiceService) { }
  ngOnInit(): void
  {
    this.loadInvoices();

  }
  loadInvoices()
  {
    this.invoicesService.getAll().subscribe(res =>
    {
      this.invoices = res.data;

    })
  }
  selectedInvoices(inv:Invoice)
  {
    this.selectedInvoice = inv;
  }
  deleteInvoices(id: number)
  {
    this.invoicesService.delete(id).subscribe(() =>
    {
      this.loadInvoices();
    })
  }
  
}
