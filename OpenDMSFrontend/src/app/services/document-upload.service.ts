import { Injectable } from '@angular/core';
import { Observable, switchMap } from 'rxjs';
import { DocumentPreviewDTO, OpenDMSBackendService } from '../generated/open-dms-backend';
import { StorageService } from './storage.service';

/** Adds a file which the user chose as a new document to a container. */
@Injectable({ providedIn: 'root' })
export class DocumentUploadService {

  constructor(private openDMSBackendService: OpenDMSBackendService, private storageService: StorageService) {
  }

  /** Uploads the given file into the given container (a storage-location or a folder) and returns the preview of the new document. */
  uploadDocument(containerId: string, file: File): Observable<DocumentPreviewDTO> {
    const accessToken: string = this.storageService.getAccessToken();
    return this.readAsBase64(file).pipe(
      switchMap(content => this.openDMSBackendService.aPIV4OpenDMSBackendAddDocumentContainerIdPost(containerId, accessToken, file.name, file.name, [], '"' + content + '"')),
      switchMap(newDocumentId => this.openDMSBackendService.aPIV4OpenDMSBackendGetDocumentPreviewGet(accessToken, newDocumentId)));
  }

  private readAsBase64(file: File): Observable<string> {
    return new Observable<string>(subscriber => {
      const reader = new FileReader();
      reader.onload = () => {
        //the result is a data-url ("data:<type>;base64,<content>"), of which only the content is sent.
        subscriber.next((reader.result as string).split(',')[1]);
        subscriber.complete();
      };
      reader.onerror = () => subscriber.error(reader.error);
      reader.readAsDataURL(file);
    });
  }
}
