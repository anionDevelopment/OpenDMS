import { Injectable } from '@angular/core';
import { Observable, forkJoin, map, of, switchMap } from 'rxjs';
import { OpenDMSBackendService } from '../generated/open-dms-backend';
import { StorageService } from './storage.service';

/** A container (a storage-location or a folder) which can be chosen from a list. */
export interface ContainerOption {
  id: string;
  /** The path of the container: the names from the storage-location down to the container itself. */
  path: string[];
}

/** Loads all containers which the logged-in user can see, so that one of them can be chosen. */
@Injectable({ providedIn: 'root' })
export class ContainerOptionsService {

  constructor(private openDMSBackendService: OpenDMSBackendService, private storageService: StorageService) {
  }

  /** Returns every storage-location and every folder below it, sorted by path. */
  getContainerOptions(): Observable<ContainerOption[]> {
    return this.openDMSBackendService.aPIV4OpenDMSBackendGetAllViewableStorageLocationsGet(this.storageService.getAccessToken()).pipe(
      switchMap(storageLocations => this.concatenate(storageLocations.map(storageLocation => this.loadContainerWithSubfolders(storageLocation.id!, [storageLocation.name!], storageLocation.containedFolderIds ?? [])))),
      map(options => options.sort((a, b) => a.path.join('/').localeCompare(b.path.join('/')))));
  }

  private loadContainerWithSubfolders(id: string, path: string[], folderIds: string[]): Observable<ContainerOption[]> {
    const subfolders: Observable<ContainerOption[]>[] = folderIds.map(folderId =>
      this.openDMSBackendService.aPIV4OpenDMSBackendGetFolderIdGet(folderId, this.storageService.getAccessToken()).pipe(
        switchMap(folder => this.loadContainerWithSubfolders(folder.id!, [...path, folder.name!], folder.containedFolderIds ?? []))));
    return this.concatenate(subfolders).pipe(map(optionsOfSubfolders => [{ id, path }, ...optionsOfSubfolders]));
  }

  private concatenate(lists: Observable<ContainerOption[]>[]): Observable<ContainerOption[]> {
    //forkJoin never emits for an empty list, so that case needs its own result.
    if (lists.length === 0) {
      return of([]);
    }
    return forkJoin(lists).pipe(map(loadedLists => loadedLists.flat()));
  }
}
