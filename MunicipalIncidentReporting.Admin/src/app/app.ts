import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { IncidentReport, IncidentReportFilters } from './models/incident-report.models';
import { IncidentReportsService } from './services/incident-reports.service';

@Component({
  selector: 'app-root',
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  private readonly incidentReportsService = inject(IncidentReportsService);

  readonly reports = signal<IncidentReport[]>([]);
  readonly selectedReport = signal<IncidentReport | null>(null);
  readonly isLoading = signal(false);
  readonly isUpdatingStatus = signal(false);
  readonly errorMessage = signal('');
  readonly statusUpdateMessage = signal('');

  readonly filters: IncidentReportFilters = {
    status: '',
    category: '',
    dateFrom: '',
    dateTo: '',
    search: ''
  };

  readonly statusForm = {
    status: '',
    notes: '',
    changedBy: 'Admin Dashboard'
  };

  readonly availableStatuses = ['Received', 'In Review', 'Assigned', 'In Progress', 'Resolved', 'Rejected'];

  readonly statusOptions = computed(() =>
    [...new Set(this.reports().map(report => report.status))].sort((left, right) => left.localeCompare(right))
  );

  readonly categoryOptions = computed(() =>
    [...new Set(this.reports().map(report => report.category))].sort((left, right) => left.localeCompare(right))
  );

  ngOnInit(): void {
    this.loadReports();
  }

  loadReports(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.incidentReportsService.getReports(this.filters).subscribe({
      next: reports => {
        this.reports.set(reports);

        const currentSelection = this.selectedReport();
        if (currentSelection) {
          const refreshedSelection = reports.find(report => report.id === currentSelection.id) ?? null;
          this.selectedReport.set(refreshedSelection);
          this.syncStatusForm(refreshedSelection);
        } else {
          this.selectedReport.set(reports[0] ?? null);
          this.syncStatusForm(reports[0] ?? null);
        }

        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load incident reports. Verify that the API is running on http://localhost:5271.');
        this.isLoading.set(false);
      }
    });
  }

  clearFilters(): void {
    this.filters.status = '';
    this.filters.category = '';
    this.filters.dateFrom = '';
    this.filters.dateTo = '';
    this.filters.search = '';
    this.loadReports();
  }

  selectReport(report: IncidentReport): void {
    this.selectedReport.set(report);
    this.syncStatusForm(report);
  }

  hasCoordinates(report: IncidentReport | null): boolean {
    return report?.latitude !== null && report?.longitude !== null;
  }

  mapUrl(report: IncidentReport): string {
    return `https://www.google.com/maps?q=${report.latitude},${report.longitude}`;
  }

  trackByReportId(_: number, report: IncidentReport): number {
    return report.id;
  }

  trackByHistoryId(_: number, historyEntry: IncidentReport['statusHistory'][number]): number {
    return historyEntry.id;
  }

  updateSelectedReportStatus(): void {
    const report = this.selectedReport();
    if (!report || !this.statusForm.status) {
      return;
    }

    this.isUpdatingStatus.set(true);
    this.errorMessage.set('');
    this.statusUpdateMessage.set('');

    this.incidentReportsService.updateStatus(report.id, this.statusForm).subscribe({
      next: updatedReport => {
        this.reports.update(reports =>
          reports.map(existingReport => existingReport.id === updatedReport.id ? updatedReport : existingReport)
        );
        this.selectedReport.set(updatedReport);
        this.syncStatusForm(updatedReport);
        this.statusForm.notes = '';
        this.statusUpdateMessage.set('Status updated successfully.');
        this.isUpdatingStatus.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to update report status. Verify that the API is running and try again.');
        this.isUpdatingStatus.set(false);
      }
    });
  }

  private syncStatusForm(report: IncidentReport | null): void {
    this.statusForm.status = report?.status ?? '';
  }
}
