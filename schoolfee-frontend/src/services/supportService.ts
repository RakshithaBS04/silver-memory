import api from './api';

export const supportService = {
  createTicket: (data: any) => {
    return api.post('/SupportTicket/create', data, {
      headers: { 'Content-Type': 'application/json' }
    });
  },

  updateTicket: (data: any) => {
    return api.put('/SupportTicket/update', data, {
      headers: { 'Content-Type': 'application/json' }
    });
  },

  getAll: () => api.get('/SupportTicket'),
  getMyTickets: () => api.get('/SupportTicket/my-tickets'),
  getById: (id: number) => api.get(`/SupportTicket/${id}`),
  
  notifyResolution: (id: number) => api.post(`/SupportTicket/notify-resolution/${id}`)
};