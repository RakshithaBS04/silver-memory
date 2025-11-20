import api from './api';

export const studentService = {
  register: async (data: any) => {
    const formData = new FormData();
    Object.entries(data).forEach(([key, value]) => {
      formData.append(key, value as string);
    });
    return api.post('/Student/register', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  },

  getAll: () => api.get('/Student'),
  getPendingApprovals: () => api.get('/Student/pending-approvals'),
  getById: (id: number) => api.get(`/Student/${id}`),
  getByParent: () => api.get('/Student/by-parent'),
  getByClassSection: (classSectionId: number) => api.get(`/Student/by-class-section/${classSectionId}`),
  
  approve: (studentId: number) => {
    const formData = new FormData();
    formData.append('studentId', studentId.toString());
    formData.append('isApproved', 'true');
    return api.post('/Student/approve', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
  }
};