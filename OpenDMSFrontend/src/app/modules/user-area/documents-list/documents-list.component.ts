import { Component, ChangeDetectionStrategy } from '@angular/core';
import { StorageService } from '../../../services/storage.service';
import { DocumentPreviewDTO, OpenDMSBackendService } from '../../../generated/open-dms-backend';
import { BehaviorSubject } from 'rxjs';
import { UserPreferencesService } from '../../../services/user-preferences.service';
import { DocumentUploadService } from '../../../services/document-upload.service';

@Component({
  selector: 'app-documents-list',
  standalone: false,
  templateUrl: './documents-list.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './documents-list.component.scss'
})
export class DocumentsListComponent {

  latestDocuments$: BehaviorSubject<DocumentPreviewDTO[]> = new BehaviorSubject<DocumentPreviewDTO[]>([]);

  /** The container which the user chose as default-target for new documents, or null if the user has none. */
  defaultContainerId: string | null = null;

  constructor(storageService: StorageService, openDMSBackendService: OpenDMSBackendService, userPreferencesService: UserPreferencesService, private documentUploadService: DocumentUploadService) {
    userPreferencesService.getPreferences().subscribe(preferences => this.defaultContainerId = preferences.defaultContainerId);
    openDMSBackendService.aPIV4OpenDMSBackendGetLatestDocumentsGet(storageService.getAccessToken()).subscribe(documents => {
      const sortedDocuments = documents.sort((a, b) => {
        const aD: Date = this.getNewestDate(a);
        const bD: Date = this.getNewestDate(b);
        if (aD < bD) {
          return 1;
        }
        if (aD > bD) {
          return -1;
        }
        return 0;
      });
      this.latestDocuments$.next(sortedDocuments);
    });
  }

  private getNewestDate(a: DocumentPreviewDTO): Date {
    if (a.versionTimestamp !== null && a.versionTimestamp !== undefined) {
      return this.parseDate(a.versionTimestamp!);
    } else {
      return this.parseDate(a.importDate!);
    }
  }

  private parseDate(str: string): Date {
    const result: Date = new Date(str);
    return result;
  }

  /** Adds the chosen file as a new document to the default-container of the user and shows it as the latest document. */
  addDocumentToDefaultContainer(event: Event): void {
    //the event comes from a file-input, so its target carries the chosen files.
    const file: File = (event.target as HTMLInputElement).files![0];
    this.documentUploadService.uploadDocument(this.defaultContainerId!, file).subscribe(newDocument => {
      this.latestDocuments$.next([newDocument, ...this.latestDocuments$.value]);
    });
  }

  private removeDocument(documentId: string) {
    const latestDocuments = this.latestDocuments$.value.filter(document => document.id! != documentId);
    this.latestDocuments$.next([...latestDocuments]);
  }
  onDocumentRemoved(documentId: string): void {
    this.removeDocument(documentId);
  }
}
