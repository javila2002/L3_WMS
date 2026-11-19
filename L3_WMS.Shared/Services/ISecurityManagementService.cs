using L3_WMS_Models;
using L3_WMS_Models.PasswordManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Services
{
    public interface ISecurityManagementService
    {
        public string? LastErrorMessage { get; }
        public Task<bool> IsEmailAllowedForPasswordChangeAsync(UserPasswordData pData);
        public Task<bool> SubmitPasswordChangeAsync(UserPasswordData pData);
        public Task<string> RequestPasswordResetAsync(UserPasswordData pData);
        public Task<Usuario?> DoLoginAsync(UserPasswordData pData);
        public Task<bool> CheckEmailExistsAsync(string email);
        public Task<bool> IsDummyPasswordAsync(string email);
    }
}
