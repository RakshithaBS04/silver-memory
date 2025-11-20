import api from './api';

export const documentService = {
  upload: (data: FormData) => {
    return api.post('/Document/upload', data, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  getAll: () => api.get('/Document'),
  getById: (id: number) => api.get(`/Document/${id}`),
  getByStudent: (studentId: number) => api.get(`/Document/by-student/${studentId}`),
  
  download: (id: number) => {
    return api.get(`/Document/download/${id}`, { responseType: 'blob' });
  },

  delete: (id: number) => api.delete(`/Document/${id}`)
};