import api from './api';

export const dashboardService = {
  getAdminDashboard: () => api.get('/dashboard/admin'),
  getParentDashboard: () => api.get('/dashboard/parent'),
  getStaffDashboard: () => api.get('/dashboard/staff')
};