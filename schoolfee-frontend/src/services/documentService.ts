import api from './api';

export interface DocumentUploadData {
  file: File;
  documentType: number;
  description?: string;
  studentId?: number;
}

export const documentService = {
  upload: async (data: FormData) => {
    try {
      const response = await api.post('/Document/upload', data, {
        headers: { 'Content-Type': 'multipart/form-data' }
      });
      return response;
    } catch (error) {
      console.error('Document upload error:', error);
      throw error;
    }
  },

  getAll: async () => {
    try {
      return await api.get('/Document');
    } catch (error) {
      console.error('Get documents error:', error);
      throw error;
    }
  },

  getById: (id: number) => api.get(`/Document/${id}`),
  getByStudent: (studentId: number) => api.get(`/Document/by-student/${studentId}`),
  
  download: (id: number) => {
    return api.get(`/Document/download/${id}`, { responseType: 'blob' });
  },

  delete: (id: number) => api.delete(`/Document/${id}`)
};