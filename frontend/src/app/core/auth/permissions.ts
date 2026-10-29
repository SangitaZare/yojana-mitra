/** Same codes as the API (YojanaMitra.Domain.Authorization.PermissionCodes). */
export const Permissions = {
  VillagersView: 'Villagers.View',
  VillagersCreate: 'Villagers.Create',
  VillagersEdit: 'Villagers.Edit',
  VillagersDelete: 'Villagers.Delete',
  EligibilityRun: 'Eligibility.Run',
  ApplicationsCreate: 'Applications.Create',
  ApplicationsUpdate: 'Applications.Update',
  ApplicationsVerify: 'Applications.Verify',
  DocumentsUpload: 'Documents.Upload',
  DocumentsVerify: 'Documents.Verify',
  ReportsViewOwn: 'Reports.ViewOwn',
  ReportsViewAll: 'Reports.ViewAll',
  ReportsExport: 'Reports.Export',
  SchemesManage: 'Schemes.Manage',
  UsersManage: 'Users.Manage',
} as const;

export type PermissionCode = (typeof Permissions)[keyof typeof Permissions];
