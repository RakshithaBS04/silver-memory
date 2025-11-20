export interface User {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
  isApproved: boolean;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phoneNumber: string;
  role: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

export interface FeeSelection {
  studentId: number;
  studentName: string;
  className: string;
  availableFees: FeeOption[];
  totalPendingAmount: number;
  nextDueDate: string;
}

export interface FeeOption {
  feeType: string;
  feeTypeName: string;
  monthlyAmount: number;
  fullYearAmount: number;
  allowsMonthlyPayment: boolean;
  allowsFullPayment: boolean;
  pendingMonths: PendingMonth[];
}

export interface PendingMonth {
  month: number;
  year: number;
  monthName: string;
  amount: number;
  fineAmount: number;
  totalAmount: number;
  dueDate: string;
  isOverdue: boolean;
}

export interface OnlinePaymentResponse {
  paymentId: number;
  receiptNumber: string;
  transactionId: string;
  amount: number;
  emailSent: boolean;
  smsSent: boolean;
}

export interface PaymentItem {
  feeType: string;
  paymentFrequency: 'Monthly' | 'Full' | 'OneTime';
  month?: number;
  year?: number;
  amount: number;
  fineAmount: number;
}

export interface OnlinePayment {
  studentId: number;
  paymentItems: PaymentItem[];
  notes?: string;
}

export interface ManualPayment {
  studentId: number | string;
  feeType: string;
  paymentFrequency: 'Monthly' | 'Yearly';
  amount: number;
  paymentMethod: 'Cash' | 'Cheque';
  transactionId?: string;
  chequeNumber?: string;
  chequeDate?: string;
  bankName?: string;
  paymentMonth?: number;
  paymentYear?: number;
  notes?: string;
}

export interface PaymentResponse {
  id: number;
  studentId: number;
  studentName: string;
  studentIdDisplay: string;
  className: string;
  feeType: string;
  feeTypeName: string;
  paymentFrequency: 'Monthly' | 'Full' | 'OneTime';
  paymentFrequencyName: string;
  baseAmount: number;
  fineAmount: number;
  totalAmount: number;
  amountPaid: number;
  balance: number;
  status: 'Pending' | 'Paid' | 'Overdue' | 'Cancelled' | 'PartiallyPaid';
  statusName: string;
  paymentMethod?: 'Online' | 'Cash' | 'Cheque';
  paymentMethodName?: string;
  transactionId?: string;
  receiptNumber?: string;
  dueDate: string;
  paidDate?: string;
  paymentMonth?: number;
  paymentYear?: number;
  monthYearDisplay?: string;
  notes?: string;
  hasReceipt: boolean;
  createdAt: string;
}

export interface PaymentHistory {
  studentId: number;
  studentName: string;
  payments: PaymentResponse[];
  totalPaid: number;
  totalPending: number;
  totalFine: number;
}