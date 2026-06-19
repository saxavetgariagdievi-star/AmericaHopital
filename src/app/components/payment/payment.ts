import { CommonModule } from '@angular/common';
import { Component, HostListener, OnInit, Renderer2 } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink, RouterLinkActive } from '@angular/router';

import { Invoice } from '../../models/invoice';
import { Payment } from '../../models/payment';
import { PaymentMethod } from '../../models/payment-method';
import { PaymentStatus } from '../../models/payment-status';

import { InvoiceService } from '../../gateway/invoice';
import { PaymentService } from '../../gateway/payment';

@Component({
  selector: 'app-payment',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive, FormsModule],
  templateUrl: './payment.html',
  styleUrls: ['./payment.css'],
})
export class PaymentComponent implements OnInit
{
  PaymentMethod = PaymentMethod;
  PaymentStatus = PaymentStatus;
  paymentMessage: string = '';
  paymentError: boolean = false;
  // Menu ===============================//
  menuOpen = false;
  isDropdownOpen: boolean = false;
  mobileMenuOpen = false;
  //==================================//
  invoices: Invoice[] = [];
  selectedInvoice?: Invoice;
  payments: Payment[] = [];
  totalPaid: number = 0;

  payment = {
    amount: 0,
    method: PaymentMethod.Cash
  };
  // ================= CRUD =================

  selectedPaymentId = 0;

  editPayment: Payment = {
    invoiceId: 0,
    amount: 0,
    method: PaymentMethod.Cash,
    status: PaymentStatus.Pending,
    transactionCode: ''
  };

  constructor(
    private invoiceService: InvoiceService,
    private paymentService: PaymentService,
    private renderer: Renderer2
  ) { }

  ngOnInit(): void
  {
    this.loadInvoices();
  }

  loadInvoices()
  {
    this.invoiceService.getAll().subscribe({
      next: (res) =>
      {
        if (res.status)
        {
          this.invoices = res.data;
        }
      },
      error: (err) => console.error(err)
    });
  }

  selectInvoices(inv: Invoice)
  {
    this.selectedInvoice = inv;

    this.payment = {
      amount: 0,
      method: PaymentMethod.Cash
    };

    this.paymentMessage = '';
    this.paymentError = false;

    this.loadPayments(inv.id);
    this.loadTotal(inv.id);
  }

  loadPayments(invoiceId: number)
  {
    this.paymentService.getByInvoice(invoiceId).subscribe(res =>
    {
      this.payments = res.data; // Payment[]
    });
  }

  loadTotal(invoiceId: number)
  {
    this.paymentService.getTotalByInvoice(invoiceId).subscribe({
      next: (res) =>
      {
        if (res.status)
        {
          this.totalPaid = res.data;
        }
      },
      error: (err) => console.error(err)
    });
  }

  loadInvoiceById(id: number)
  {
    this.invoiceService.getById(id).subscribe({
      next: (res) =>
      {
        if (res.status)
        {
          this.selectedInvoice = res.data;
        }
      },
      error: (err) => console.error(err)
    });
  }

  makePayment()
  {
    if (!this.selectedInvoice)
    {
      this.setMessage('Please select an invoice first', true);
      return;
    }

    if (!this.payment.amount || this.payment.amount <= 0)
    {
      this.setMessage('Invalid payment amount', true);
      return;
    }

    this.paymentService.processPayment({
      invoiceId: this.selectedInvoice.id,
      amount: this.payment.amount,
      method: this.payment.method
    }).subscribe({
      next: (res) =>
      {
        if (res.status)
        {
          this.setMessage('Payment successful', false);

          this.loadPayments(this.selectedInvoice!.id);
          this.loadTotal(this.selectedInvoice!.id);
          this.loadInvoiceById(this.selectedInvoice!.id);

          this.payment.amount = 0;
        }
        else
        {
          this.setMessage(res.message || 'Payment failed', true);
        }
      },
      error: (err) =>
      {
        this.setMessage(err?.error?.message || 'Payment failed', true);
      }
    });
  }

  getRemaining(): number
  {
    if (!this.selectedInvoice) return 0;

    return Math.max(
      0,
      this.selectedInvoice.amount - this.totalPaid
    );
  }

  getMethodName(method: number): string
  {
    return PaymentMethod[method];
  }

  getStatusName(status: number): string
  {
    return PaymentStatus[status];
  }

  setMessage(msg: string, error: boolean)
  {
    this.paymentMessage = msg;
    this.paymentError = error;

    setTimeout(() =>
    {
      this.paymentMessage = '';
    }, 3000);
  }

  toggleMenu()
  {
    this.menuOpen = !this.menuOpen;
  }

  /* ================= MOBILE MENU ================= */
  toggleMobileMenu(): void
  {
    this.mobileMenuOpen = !this.mobileMenuOpen;

    this.renderer.setStyle(
      document.body,
      'overflow',
      this.mobileMenuOpen ? 'hidden' : 'auto'
    );
  }

  // ================= DROPDOWN =================
  toggleDropdown(event: Event): void
  {
    event.stopPropagation();
    this.isDropdownOpen = !this.isDropdownOpen;
  }
  /* CLOSE ALL */
  closeAllMenus(): void
  {
    this.mobileMenuOpen = false;
    this.menuOpen = false;

    this.renderer.setStyle(
      document.body,
      'overflow',
      'auto'
    );
  }
  // ========================= Menu Open ========================//
  @HostListener('document:keydown.escape')
  onEscape(): void
  {
    this.closeAllMenus();
  }
  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event): void
  {

    const target = event.target as HTMLElement;

    // dropdown xaricinə click
    if (!target.closest('.dropdown'))
    {
      this.isDropdownOpen = false;
      this.menuOpen = false;
    }

    // burger xaricinə click
    if (
      !target.closest('.burger') &&
      !target.closest('.navbar')
    )
    {
      this.mobileMenuOpen = false;

      this.renderer.setStyle(
        document.body,
        'overflow',
        'auto'
      );
    }
  }

  // ================= GET PAYMENT BY ID =================

  getPaymentById(id: number): void
  {
    this.paymentService.getById(id).subscribe({
      next: (res) =>
      {
        if (res.status)
        {
          this.editPayment = { ...res.data };
          this.selectedPaymentId = id;
        }
      },
      error: (err) =>
      {
        console.error(err);
        this.setMessage('Payment tapılmadı', true);
      }
    });
  }

  // ================= UPDATE PAYMENT =================

  updatePayment(): void
  {
    if (!this.selectedPaymentId)
    {
      this.setMessage('Payment seçilməyib', true);
      return;
    }

    this.paymentService
      .update(this.selectedPaymentId, this.editPayment)
      .subscribe({
        next: (res) =>
        {
          if (res.status)
          {
            this.setMessage(
              'Payment uğurla yeniləndi',
              false
            );

            if (this.selectedInvoice)
            {
              this.loadPayments(this.selectedInvoice.id);
              this.loadTotal(this.selectedInvoice.id);
              this.loadInvoiceById(this.selectedInvoice.id);
            }

            this.selectedPaymentId = 0;
          }
        },
        error: (err) =>
        {
          console.error(err);
          this.setMessage(
            'Payment yenilənmədi',
            true
          );
        }
      });
  }

  // ================= DELETE PAYMENT =================

  deletePayment(id: number): void
  {
    if (!confirm('Payment silinsin?'))
    {
      return;
    }

    this.paymentService.delete(id).subscribe({
      next: (res) =>
      {
        if (res.status)
        {
          this.setMessage(
            'Payment silindi',
            false
          );

          if (this.selectedInvoice)
          {
            this.loadPayments(this.selectedInvoice.id);
            this.loadTotal(this.selectedInvoice.id);
            this.loadInvoiceById(this.selectedInvoice.id);
          }
        }
      },
      error: (err) =>
      {
        console.error(err);
        this.setMessage(
          'Payment silinmədi',
          true
        );
      }
    });
  }
}
