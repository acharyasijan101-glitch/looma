import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { AuthService } from '../../../services/auth.service';

interface Permission {
  id: number;
  name: string;
  resource: string;
  action: string;
  scope: string | null;
  description: string;
  category: string;
}

interface Role {
  id: number;
  name: string;
  description: string;
  userType: string;
  isSystemRole: boolean;
  permissionCount: number;
  permissions: Permission[];
}

@Component({
  selector: 'app-roles',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './roles.component.html',
  styleUrls: ['./roles.component.scss']
})
export class RolesComponent implements OnInit {
  roles: Role[] = [];
  permissions: Permission[] = [];
  groupedPermissions: any[] = [];
  
  showModal = false;
  isEditing = false;
  currentRole: any = {
    name: '',
    description: '',
    userType: 'Buyer',
    permissionIds: []
  };

  userTypes = ['Admin', 'Artisan', 'Buyer'];
  loading = false;
  error = '';

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  ngOnInit() {
    this.loadRoles();
    this.loadPermissions();
  }

  private getHeaders(): HttpHeaders {
    const token = this.authService.getToken();
    return new HttpHeaders().set('Authorization', `Bearer ${token}`);
  }

  loadRoles() {
    this.loading = true;
    this.http.get<Role[]>('http://localhost:5297/api/roles', { headers: this.getHeaders() })
      .subscribe({
        next: (data) => {
          this.roles = data;
          this.loading = false;
        },
        error: (err) => {
          this.error = 'Failed to load roles';
          this.loading = false;
          console.error(err);
        }
      });
  }

  loadPermissions() {
    this.http.get<any[]>('http://localhost:5297/api/permissions/grouped', { headers: this.getHeaders() })
      .subscribe({
        next: (data) => {
          this.groupedPermissions = data;
        },
        error: (err) => {
          console.error('Failed to load permissions', err);
        }
      });
  }

  openCreateModal() {
    this.isEditing = false;
    this.currentRole = {
      name: '',
      description: '',
      userType: 'Buyer',
      permissionIds: []
    };
    this.showModal = true;
  }

  openEditModal(role: Role) {
    this.isEditing = true;
    this.currentRole = {
      id: role.id,
      name: role.name,
      description: role.description,
      userType: role.userType,
      permissionIds: role.permissions.map(p => p.id)
    };
    this.showModal = true;
  }

  closeModal() {
    this.showModal = false;
    this.error = '';
  }

  togglePermission(permissionId: number) {
    const index = this.currentRole.permissionIds.indexOf(permissionId);
    if (index > -1) {
      this.currentRole.permissionIds.splice(index, 1);
    } else {
      this.currentRole.permissionIds.push(permissionId);
    }
  }

  isPermissionSelected(permissionId: number): boolean {
    return this.currentRole.permissionIds.includes(permissionId);
  }

  saveRole() {
    this.loading = true;
    this.error = '';

    const request = this.isEditing
      ? this.http.put(`http://localhost:5297/api/roles/${this.currentRole.id}`, this.currentRole, { headers: this.getHeaders() })
      : this.http.post('http://localhost:5297/api/roles', this.currentRole, { headers: this.getHeaders() });

    request.subscribe({
      next: () => {
        this.loadRoles();
        this.closeModal();
        this.loading = false;
      },
      error: (err) => {
        this.error = err.error?.message || 'Failed to save role';
        this.loading = false;
      }
    });
  }

  deleteRole(role: Role) {
    if (role.isSystemRole) {
      alert('Cannot delete system roles');
      return;
    }

    if (!confirm(`Are you sure you want to delete the role "${role.name}"?`)) {
      return;
    }

    this.http.delete(`http://localhost:5297/api/roles/${role.id}`, { headers: this.getHeaders() })
      .subscribe({
        next: () => {
          this.loadRoles();
        },
        error: (err) => {
          alert(err.error?.message || 'Failed to delete role');
        }
      });
  }
}
