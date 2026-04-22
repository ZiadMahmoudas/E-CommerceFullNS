import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  Validators,
} from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Auth } from '../../core/services/auth';
import { ContactService } from '../../core/services/ContactService';

@Component({
  selector: 'app-contact-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './contact.html',
  styleUrl: './contact.scss',
})
export class Contact implements OnInit {
  contactForm!: FormGroup;
  focusedControl: string | null = null;

  constructor(
    private fb: FormBuilder,
    private toastr: ToastrService,
    private Contact: ContactService,
  ) {}

  ngOnInit(): void {
    this.contactForm = this.fb.group({
      name: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      message: ['', Validators.required],
    });
  }

  get f() {
    return this.contactForm.controls;
  }

  onFocus(controlName: string): void {
    this.focusedControl = controlName;
  }

  onBlur(): void {
    this.focusedControl = null;
  }

  onSubmit() {
    if (this.contactForm.valid) {
      this.sendContactForm(this.contactForm.value);
    } else {
      this.toastr.warning('Please fill in all the fields.');
    }
  }
  resetForm() {
    this.contactForm.reset();
  }
  sendContactForm(data: any) {
    this.Contact.Contact(data).subscribe({
      next: (response: any) => {
        this.toastr.success(
          'Thank you! The message has been sent successfully.'
        );
        this.resetForm();
      },
      error: (error: any) => {
        this.toastr.error(
          'حدث خطأ أثناء إرسال الرسالة. يرجى المحاولة مرة أخرى.'
        );
      },
    });

    console.log('Form Submitted Successfully:', this.contactForm.value);
    this.contactForm.reset();
  }
}
