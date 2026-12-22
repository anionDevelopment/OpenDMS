import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { OpenDMSBackendService } from '../generated/open-dms-backend';
import { StorageService } from './storage.service';

/** The reason which is recorded in the audit-log of the backend for a deletion in the web-application, because the user is not asked for one. */
export const reasonOfDeletionByUser = 'Deleted by the user in the web-application.';

/** Deletes content (a storage-location, a folder or a document) on behalf of the logged-in user. */
@Injectable({ providedIn: 'root' })
export class ContentDeletionService {

  constructor(private openDMSBackendService: OpenDMSBackendService, private storageService: StorageService) {
  }

  /** Marks the given content as deleted. The deletion of a container includes everything it contains. */
  softDelete(contentId: string): Observable<void> {
    //the backend rejects a deletion without a reason. The reason is the entire body, and the http-client sends a string as it is, so it has to be converted to json here.
    return this.openDMSBackendService.aPIV4OpenDMSBackendSoftDeleteContainerOrContaineeIdDelete(contentId, this.storageService.getAccessToken(), JSON.stringify(reasonOfDeletionByUser));
  }
}
