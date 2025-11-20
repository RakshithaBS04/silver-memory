import api from './api';

// Centralized service for parallel API calls using Promise.all
export const parallelApiService = {
  // Dashboard data fetching
  fetchDashboardData: async (userRole: string) => {
    const calls = [
      api.get('/Student').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/Payment').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/Notification/unread-count').catch(() => ({ data: { success: false, data: 0 } }))
    ];

    if (userRole === 'Admin') {
      calls.push(
        api.get('/User').catch(() => ({ data: { success: false, data: [] } })),
        api.get('/Payment/statistics').catch(() => ({ data: { success: false, data: {} } }))
      );
    }

    return Promise.all(calls);
  },

  // Payment portal initialization
  fetchPaymentPortalData: async (studentId: number) => {
    return Promise.all([
      api.get(`/Payment/fee-options/${studentId}`).catch(() => ({ data: { success: false, data: null } })),
      api.get(`/Payment/history/${studentId}`).catch(() => ({ data: { success: false, data: [] } })),
      api.get(`/Student/${studentId}`).catch(() => ({ data: { success: false, data: null } }))
    ]);
  },

  // Payments page data
  fetchPaymentsData: async () => {
    return Promise.all([
      api.get('/Payment').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/Student').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/Payment/statistics').catch(() => ({ data: { success: false, data: {} } })),
      api.get('/Payment/overdue').catch(() => ({ data: { success: false, data: [] } }))
    ]);
  },

  // Documents page data
  fetchDocumentsData: async () => {
    return Promise.all([
      api.get('/Document').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/Student').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/Document/categories').catch(() => ({ data: { success: false, data: [] } }))
    ]);
  },

  // Support tickets data
  fetchSupportData: async (userRole: string) => {
    const endpoint = userRole === 'Admin' ? '/SupportTicket' : '/SupportTicket/my-tickets';
    return Promise.all([
      api.get(endpoint).catch(() => ({ data: { success: false, data: [] } })),
      api.get('/User').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/SupportTicket/categories').catch(() => ({ data: { success: false, data: [] } }))
    ]);
  },

  // Bus service data
  fetchBusServiceData: async (userRole: string) => {
    const endpoint = userRole === 'Admin' ? '/BusService' : '/BusService/by-student/1';
    return Promise.all([
      api.get(endpoint).catch(() => ({ data: { success: false, data: [] } })),
      api.get('/Student').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/BusService/routes').catch(() => ({ data: { success: false, data: [] } }))
    ]);
  },

  // Students page data
  fetchStudentsData: async () => {
    return Promise.all([
      api.get('/Student').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/Student/pending-approvals').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/ClassSection').catch(() => ({ data: { success: false, data: [] } }))
    ]);
  },

  // Users page data
  fetchUsersData: async () => {
    return Promise.all([
      api.get('/User').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/User/pending-approvals').catch(() => ({ data: { success: false, data: [] } })),
      api.get('/User/by-role/Staff').catch(() => ({ data: { success: false, data: [] } }))
    ]);
  }
};

// Usage examples:
// const [students, classes, pending] = await parallelApiService.fetchStudentsData();
// const [users, pendingUsers, roles] = await parallelApiService.fetchUsersData();
// const results = await parallelApiService.fetchDashboardData(userRole);