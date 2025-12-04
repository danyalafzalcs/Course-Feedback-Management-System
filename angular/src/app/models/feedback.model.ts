export interface FeedbackDto {
  id: number; 
  studentName: string;
  courseId: number;
  comment: string;
  rating: number;
  createdDate: string;
  proofFileUrl?: string;
}

export interface CreateFeedbackInput {
  studentName: string;
  courseId: number;
  comment: string;
  rating: number;
  proof?: File;
}

export interface UpdateFeedbackInput {
  studentName: string;
  comment: string;
  rating: number;
  proof?: File;
}
