import api from './api';

export const busService = {
  createRequest: (data: any) => {
    const formData = new FormData();
    Object.entries(data).forEach(([key, value]) => {
      formData.append(key, value as string);
    });
    return api.post('/BusService/request', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  processRequest: (data: any) => {
    const formData = new FormData();
    Object.entries(data).forEach(([key, value]) => {
      formData.append(key, value as string);
    });
    return api.post('/BusService/process', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  getAll: () => api.get('/BusService'),
  getByStudent: (studentId: number) => api.get(`/BusService/by-student/${studentId}`),
  getPending: () => api.get('/BusService/pending')
};