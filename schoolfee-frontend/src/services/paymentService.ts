import api from './api';
import type { FeeSelection, OnlinePayment, ManualPayment, PaymentHistory, PaymentResponse } from '../types';

// Input validation helpers
const validateStudentId = (studentId: number): boolean => {
  return Number.isInteger(studentId) && studentId > 0;
};

const validatePaymentData = (data: OnlinePayment): boolean => {
  return validateStudentId(data.studentId) && 
         Array.isArray(data.paymentItems) && 
         data.paymentItems.length > 0;
};

export const paymentService = {
  // Get fee options for student (Parent Portal)
  getFeeOptions: (studentId: number) => {
    if (!validateStudentId(studentId)) {
      return Promise.reject(new Error('Invalid student ID'));
    }
    return api.get<FeeSelection>(`/Payment/fee-options/${studentId}`);
  },

  // Initiate online payment (Parent Portal)
  initiateOnlinePayment: (data: OnlinePayment) => {
    if (!validatePaymentData(data)) {
      return Promise.reject(new Error('Invalid payment data'));
    }
    
    // Clean and validate the data before sending
    const cleanedData = {
      studentId: data.studentId,
      notes: (data.notes || '').trim(),
      paymentItems: data.paymentItems.map(item => ({
        feeType: item.feeType,
        paymentFrequency: item.paymentFrequency,
        amount: item.amount,
        fineAmount: item.fineAmount,
        ...(item.month && { month: item.month }),
        ...(item.year && { year: item.year })
      }))
    };
    
    return api.post('/Payment/online-payment', cleanedData, {
      headers: { 'Content-Type': 'application/json' }
    });
  },

  // Record manual payment (Admin/Staff)
  recordManualPayment: (data: ManualPayment) => {
    const formData = new FormData();
    Object.entries(data).forEach(([key, value]) => {
      if (value !== undefined && value !== null) {
        formData.append(key, value.toString());
      }
    });
    return api.post<PaymentResponse>('/Payment/manual-payment', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  // Get payment history for student
  getPaymentHistory: (studentId: number) => 
    api.get<PaymentHistory>(`/Payment/history/${studentId}`),

  // Get all payments with filters (Admin/Staff)
  getAllPayments: (filters?: {
    studentId?: number;
    status?: string;
    search?: string;
    month?: number;
    year?: number;
  }) => {
    const params = new URLSearchParams();
    if (filters?.studentId) params.append('studentId', filters.studentId.toString());
    if (filters?.status) params.append('status', filters.status);
    if (filters?.search) params.append('search', filters.search);
    if (filters?.month) params.append('month', filters.month.toString());
    if (filters?.year) params.append('year', filters.year.toString());
    
    return api.get<PaymentResponse[]>(`/Payment?${params.toString()}`);
  },

  // Get overdue payments
  getOverduePayments: () => 
    api.get<PaymentResponse[]>('/Payment/overdue'),

  // Download receipt
  downloadReceipt: (paymentId: number) => 
    api.get(`/Payment/receipt/${paymentId}`, { responseType: 'blob' }),

  // Generate receipt
  generateReceipt: (paymentId: number) => 
    api.post(`/Payment/generate-receipt/${paymentId}`, new FormData(), {
      headers: { 'Content-Type': 'multipart/form-data' }
    }),

  // Send payment reminders
  sendReminders: () => 
    api.post('/Payment/send-reminders', new FormData(), {
      headers: { 'Content-Type': 'multipart/form-data' }
    }),

  // Get payment statistics
  getStatistics: (filters?: {
    classId?: number;
    month?: number;
    year?: number;
  }) => {
    const params = new URLSearchParams();
    if (filters?.classId) params.append('classId', filters.classId.toString());
    if (filters?.month) params.append('month', filters.month.toString());
    if (filters?.year) params.append('year', filters.year.toString());
    
    return api.get(`/Payment/statistics?${params.toString()}`);
  },

  // Export payments
  exportPayments: (filters?: {
    classId?: number;
    month?: number;
    year?: number;
  }) => {
    const params = new URLSearchParams();
    if (filters?.classId) params.append('classId', filters.classId.toString());
    if (filters?.month) params.append('month', filters.month.toString());
    if (filters?.year) params.append('year', filters.year.toString());
    
    return api.get(`/Payment/export?${params.toString()}`, { responseType: 'blob' });
  },

  // Bulk payment processing
  processBulkPayment: (data: any) => {
    const formData = new FormData();
    Object.entries(data).forEach(([key, value]) => {
      if (value !== undefined && value !== null) {
        formData.append(key, value.toString());
      }
    });
    return api.post('/Payment/bulk-payment', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  }
};