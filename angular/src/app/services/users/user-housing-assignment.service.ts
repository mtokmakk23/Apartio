import { Rest, RestService } from '@abp/ng.core';
import { Injectable } from '@angular/core';

export interface UserHousingAssignmentDto {
  id: string;
  userId: string;
  housingId: string;
  blockId?: string | null;
  unitId?: string | null;
}

export interface CreateUserHousingAssignmentDto {
  userId: string;
  housingId: string;
  blockId?: string | null;
  unitId?: string | null;
}

@Injectable({
  providedIn: 'root',
})
export class UserHousingAssignmentService {
  apiName = 'Default';
  constructor(private restService: RestService) {}

  getList = (userId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, UserHousingAssignmentDto[]>(
      {
        method: 'GET',
        url: '/api/app/user-housing-assignment',
        params: { userId },
      },
      { apiName: this.apiName, ...config }
    );

  create = (input: CreateUserHousingAssignmentDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>(
      {
        method: 'POST',
        url: '/api/app/user-housing-assignment',
        body: input,
      },
      { apiName: this.apiName, ...config }
    );

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>(
      {
        method: 'DELETE',
        url: `/api/app/user-housing-assignment/${id}`,
      },
      { apiName: this.apiName, ...config }
    );
}
