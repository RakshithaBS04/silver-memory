import api from './api';

export interface ConsolidatedDashboardData {
  payments: any[];
  students: any[];
  users: any[];
  unreadCount: number;
  pendingApprovals: number;
  adminData?: any;
  parentData?: any;
  staffData?: any;
}

export const dashboardService = {
  getConsolidatedDashboard: async (): Promise<ConsolidatedDashboardData> => {
    const response = await api.get('/Dashboard/consolidated');
    return response.data.data;
  }
};