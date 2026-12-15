import { CurrentUserDto } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { Component, Input, OnInit } from '@angular/core';
import { firstValueFrom, takeUntil } from 'rxjs';
import { RoleDto, UserDto } from 'src/app/services/users/models';
import { UserServiceService } from 'src/app/services/users/user-service.service';
import { CurrentUserServiceService } from 'src/app/services/utils/current-user-service/current-user-service.service';
import { NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import { BlockDto, HousingDto, HousingService } from '@proxy/housings';
import { UserHousingAssignmentDto, UserHousingAssignmentService } from 'src/app/services/users/user-housing-assignment.service';

@Component({
  selector: 'app-user-add-or-update',
  templateUrl: './user-add-or-update.component.html',
  styleUrl: './user-add-or-update.component.scss',
})
export class UserAddOrUpdateComponent implements OnInit {
  //#region fields
  @Input() data: any;
  @Input() modalRef: NgbModalRef;
  user: UserDto = {
    userName: '',
    tenantId: '',
    name: '',
    password: '',
    surname: '',
    email: '',
    emailConfirmed: false,
    phoneNumber: '',
    phoneNumberConfirmed: false,
    isActive: true,
    lockoutEnd: undefined,
    lockoutEnabled: true,
    extraProperties: {
      IsAdmin: false,
      CustomerNo: '',
    },
    concurrencyStamp: '',
    creationTime: undefined,
    creatorId: '',
    lastModificationTime: undefined,
    lastModifierId: '',
    isDeleted: false,
    deleterId: '',
    deletionTime: undefined,
  };
  roles: RoleDto[];
  userRoles: RoleDto[] = [];
  currentUser: CurrentUserDto;
  housings: HousingDto[] = [];
  allBlocks: BlockDto[] = [];
  assignments: UserHousingAssignmentDto[] = [];
  newAssignment: { housingId: string | null; blockId: string | null } = { housingId: null, blockId: null };
  isAssignmentSaving = false;

  //#endregion

  //#region ctor
  constructor(
    private userService: UserServiceService,
    public currentUserInfoService: CurrentUserServiceService,
    private toaster: ToasterService,
    private housingService: HousingService,
    private assignmentService: UserHousingAssignmentService
  ) {
    this.currentUser = this.currentUserInfoService.currentUser.value;
  }

  //#endregion

  //#region utils

  async getUserById(id: string): Promise<void> {
    this.user = await firstValueFrom(this.userService.get(id));
  }
  async loadRoles(): Promise<void> {
    this.roles = (await firstValueFrom(this.userService.getRoles())).items;

    if (this.data.id == null) {
      this.roles.filter(r => r.isDefault == true).forEach(r => (r.isChecked = true));
      if (this.roles.filter(r => r.isDefault == true).length > 0)
        this.userRoles.push(this.roles.filter(r => r.isDefault == true)[0]);
    } else this.getUserRolesById(this.data.id);
  }
  async loadAssignmentData(): Promise<void> {
    this.housings = await firstValueFrom(this.housingService.getList());
    if (this.housings.length > 0) {
      this.allBlocks = await firstValueFrom(
        this.housingService.getBlockList({ housingIds: this.housings.map(h => h.id) })
      );
    }
    await this.reloadAssignments();
  }

  async reloadAssignments(): Promise<void> {
    this.assignments = await firstValueFrom(this.assignmentService.getList(this.data.id));
  }

  availableBlocks(): BlockDto[] {
    return this.allBlocks.filter(b => b.housingId === this.newAssignment.housingId);
  }

  housingName(housingId: string): string {
    return this.housings.find(h => h.id === housingId)?.name ?? '';
  }

  blockLabel(blockId: string | null | undefined): string {
    if (!blockId) {
      return 'Tüm konut';
    }
    return this.allBlocks.find(b => b.id === blockId)?.blockName ?? '';
  }

  async addAssignment(): Promise<void> {
    if (!this.newAssignment.housingId || this.isAssignmentSaving) {
      return;
    }
    this.isAssignmentSaving = true;
    try {
      await firstValueFrom(
        this.assignmentService.create({
          userId: this.data.id,
          housingId: this.newAssignment.housingId,
          blockId: this.newAssignment.blockId,
          unitId: null,
        })
      );
      this.newAssignment = { housingId: null, blockId: null };
      await this.reloadAssignments();
    } catch {
      // The ABP error interceptor already shows the server message.
    } finally {
      this.isAssignmentSaving = false;
    }
  }

  async removeAssignment(id: string): Promise<void> {
    if (this.isAssignmentSaving) {
      return;
    }
    this.isAssignmentSaving = true;
    try {
      await firstValueFrom(this.assignmentService.delete(id));
      await this.reloadAssignments();
    } catch {
      // The ABP error interceptor already shows the server message.
    } finally {
      this.isAssignmentSaving = false;
    }
  }

  async getUserRolesById(id: string): Promise<void> {
    this.userRoles = (await firstValueFrom(this.userService.getRolesById(id))).items;
    this.userRoles.forEach(u => (u.isChecked = true));
    this.userRoles.forEach(u => {
      this.roles.filter(r => r.id == u.id)[0].isChecked = true;
    });
  }
  async addOrUpdateUser() {
    if (!this.user.extraProperties.IsAdmin) {
      if (this.user.extraProperties.CustomerNo == '') {
        this.toaster.error('Müşteri Seçilmeden Kullanıcı Oluşturamazsınız!', 'Dikkat');
        return;
      }
    }
    if (!this.currentUser.roles.some(x => x == 'admin' || x == 'developer')) {
      var userName = this.user.userName?.toLocaleLowerCase('tr');
      if (userName.includes('admin') || userName.includes('developer')) {
        this.toaster.warn('Admin ve Developer kullanıcı adı alınamaz!', 'Dikkat');
        return;
      }
    }
    var tempUserRoleNames: string[] = [];
    this.userRoles.forEach(x => {
      tempUserRoleNames.push(x.name);
    });

    if (this.data.id == null) {
      var response = await firstValueFrom(this.userService.add(this.user));
      await firstValueFrom(this.userService.putRoles(response.id, tempUserRoleNames));
    } else {
      await firstValueFrom(this.userService.update(this.user.id, this.user));
      await firstValueFrom(this.userService.putRoles(this.user.id, tempUserRoleNames));
    }
    this.modalRef.close();
  }
  //#endregion

  //#region methods
  async ngOnInit(): Promise<void> {
    await this.loadRoles();
    if (this.data.id != null) {
      await this.getUserById(this.data.id);
      if (this.currentUserInfoService.isAdmin) {
        await this.loadAssignmentData();
      }
    }
    if (!this.currentUserInfoService.isAdmin) {
      this.user.extraProperties.CustomerNo = this.currentUserInfoService.customerNo;
    }
  }
  changeUserRoles(roleId: string) {
    if (this.roles.filter(x => x.id == roleId)[0].isChecked)
      this.userRoles.push(this.roles.filter(x => x.id == roleId)[0]);
    else this.userRoles = this.userRoles.filter(x => x.id != roleId);
  }
  //#endregion
}
