export interface ReportImage {
  id: number;
  fileName: string;
  contentType: string;
  url: string;
  uploadedAtUtc: string;
}

export interface ReportStatusHistory {
  id: number;
  status: string;
  notes: string;
  changedBy: string;
  changedAtUtc: string;
}

export interface IncidentReport {
  id: number;
  folio: string;
  phoneNumber: string;
  citizenName: string;
  description: string;
  category: string;
  latitude: number | null;
  longitude: number | null;
  address: string;
  status: string;
  createdAt: string;
  updatedAt: string;
  images: ReportImage[];
  statusHistory: ReportStatusHistory[];
}

export interface IncidentReportFilters {
  status: string;
  category: string;
  dateFrom: string;
  dateTo: string;
  search: string;
}

export interface UpdateIncidentStatusRequest {
  status: string;
  notes: string;
  changedBy: string;
}
