const fs = require('fs');
const path = require('path');

const srcAppDir = path.join(__dirname, 'src', 'app');

const dirsToCreate = [
  'core/services',
  'core/guards',
  'shared/models',
  'features/auth/login',
  'features/auth/register',
  'features/admin/admin-dashboard',
  'features/booking/dashboard',
  'features/public/home'
];

dirsToCreate.forEach(dir => {
  fs.mkdirSync(path.join(srcAppDir, dir), { recursive: true });
});

// Safely move files if they exist
function moveSafe(oldPath, newPath) {
    if (fs.existsSync(oldPath)) fs.renameSync(oldPath, newPath);
}

// Move models
moveSafe(path.join(srcAppDir, 'models/models.ts'), path.join(srcAppDir, 'shared/models/models.ts'));

// Move services
moveSafe(path.join(srcAppDir, 'services/auth.service.ts'), path.join(srcAppDir, 'core/services/auth.service.ts'));
moveSafe(path.join(srcAppDir, 'services/booking.service.ts'), path.join(srcAppDir, 'core/services/booking.service.ts'));
moveSafe(path.join(srcAppDir, 'services/flight.service.ts'), path.join(srcAppDir, 'core/services/flight.service.ts'));
moveSafe(path.join(srcAppDir, 'services/user.service.ts'), path.join(srcAppDir, 'core/services/user.service.ts'));

// Move guards
moveSafe(path.join(srcAppDir, 'guards/auth.guard.ts'), path.join(srcAppDir, 'core/guards/auth.guard.ts'));
moveSafe(path.join(srcAppDir, 'guards/admin.guard.ts'), path.join(srcAppDir, 'core/guards/admin.guard.ts'));

// Move components
moveSafe(path.join(srcAppDir, 'components/login/login.component.ts'), path.join(srcAppDir, 'features/auth/login/login.component.ts'));
moveSafe(path.join(srcAppDir, 'components/login/login.component.html'), path.join(srcAppDir, 'features/auth/login/login.component.html'));
moveSafe(path.join(srcAppDir, 'components/login/login.component.css'), path.join(srcAppDir, 'features/auth/login/login.component.css'));

moveSafe(path.join(srcAppDir, 'components/register/register.component.ts'), path.join(srcAppDir, 'features/auth/register/register.component.ts'));
moveSafe(path.join(srcAppDir, 'components/register/register.component.html'), path.join(srcAppDir, 'features/auth/register/register.component.html'));
moveSafe(path.join(srcAppDir, 'components/register/register.component.css'), path.join(srcAppDir, 'features/auth/register/register.component.css'));

moveSafe(path.join(srcAppDir, 'components/admin-dashboard/admin-dashboard.component.ts'), path.join(srcAppDir, 'features/admin/admin-dashboard/admin-dashboard.component.ts'));
moveSafe(path.join(srcAppDir, 'components/admin-dashboard/admin-dashboard.component.html'), path.join(srcAppDir, 'features/admin/admin-dashboard/admin-dashboard.component.html'));
moveSafe(path.join(srcAppDir, 'components/admin-dashboard/admin-dashboard.component.css'), path.join(srcAppDir, 'features/admin/admin-dashboard/admin-dashboard.component.css'));

moveSafe(path.join(srcAppDir, 'components/dashboard/dashboard.component.ts'), path.join(srcAppDir, 'features/booking/dashboard/dashboard.component.ts'));
moveSafe(path.join(srcAppDir, 'components/dashboard/dashboard.component.html'), path.join(srcAppDir, 'features/booking/dashboard/dashboard.component.html'));
moveSafe(path.join(srcAppDir, 'components/dashboard/dashboard.component.css'), path.join(srcAppDir, 'features/booking/dashboard/dashboard.component.css'));

moveSafe(path.join(srcAppDir, 'components/home/home.component.ts'), path.join(srcAppDir, 'features/public/home/home.component.ts'));
moveSafe(path.join(srcAppDir, 'components/home/home.component.html'), path.join(srcAppDir, 'features/public/home/home.component.html'));
moveSafe(path.join(srcAppDir, 'components/home/home.component.css'), path.join(srcAppDir, 'features/public/home/home.component.css'));

// Read all TS files and replace imports globally
function processDirectory(directory) {
  const files = fs.readdirSync(directory);
  for (const file of files) {
    const fullPath = path.join(directory, file);
    const stat = fs.statSync(fullPath);
    if (stat.isDirectory()) {
      processDirectory(fullPath);
    } else if (fullPath.endsWith('.ts')) {
      let content = fs.readFileSync(fullPath, 'utf8');
      
      content = content.replace(/from\s+['"]([^'"]+)['"]/g, (match, importPath) => {
        if (!importPath.startsWith('.')) return match;

        let newImportPath = importPath;
        let resolvedPath = path.resolve(path.dirname(fullPath), importPath);
        
        let targetPath = null;
        if (resolvedPath.endsWith('models\\models') || resolvedPath.endsWith('models/models')) targetPath = 'shared/models/models';
        else if (resolvedPath.endsWith('services\\auth.service') || resolvedPath.endsWith('services/auth.service')) targetPath = 'core/services/auth.service';
        else if (resolvedPath.endsWith('services\\booking.service') || resolvedPath.endsWith('services/booking.service')) targetPath = 'core/services/booking.service';
        else if (resolvedPath.endsWith('services\\flight.service') || resolvedPath.endsWith('services/flight.service')) targetPath = 'core/services/flight.service';
        else if (resolvedPath.endsWith('services\\user.service') || resolvedPath.endsWith('services/user.service')) targetPath = 'core/services/user.service';
        else if (resolvedPath.endsWith('guards\\auth.guard') || resolvedPath.endsWith('guards/auth.guard')) targetPath = 'core/guards/auth.guard';
        else if (resolvedPath.endsWith('guards\\admin.guard') || resolvedPath.endsWith('guards/admin.guard')) targetPath = 'core/guards/admin.guard';
        else if (resolvedPath.endsWith('components\\login\\login.component') || resolvedPath.endsWith('components/login/login.component')) targetPath = 'features/auth/login/login.component';
        else if (resolvedPath.endsWith('components\\register\\register.component') || resolvedPath.endsWith('components/register/register.component')) targetPath = 'features/auth/register/register.component';
        else if (resolvedPath.endsWith('components\\admin-dashboard\\admin-dashboard.component') || resolvedPath.endsWith('components/admin-dashboard/admin-dashboard.component')) targetPath = 'features/admin/admin-dashboard/admin-dashboard.component';
        else if (resolvedPath.endsWith('components\\dashboard\\dashboard.component') || resolvedPath.endsWith('components/dashboard/dashboard.component')) targetPath = 'features/booking/dashboard/dashboard.component';
        else if (resolvedPath.endsWith('components\\home\\home.component') || resolvedPath.endsWith('components/home/home.component')) targetPath = 'features/public/home/home.component';
        
        if (targetPath) {
           newImportPath = path.relative(path.dirname(fullPath), path.join(srcAppDir, targetPath));
           newImportPath = newImportPath.replace(/\\/g, '/');
           if (!newImportPath.startsWith('.')) newImportPath = './' + newImportPath;
        }

        return `from '${newImportPath}'`;
      });

      fs.writeFileSync(fullPath, content);
    }
  }
}

processDirectory(srcAppDir);

// Delete old empty directories safely
['models', 'services', 'guards', 'components/login', 'components/register', 'components/admin-dashboard', 'components/dashboard', 'components/home', 'components'].forEach(d => {
    let p = path.join(srcAppDir, d);
    if (fs.existsSync(p)) {
        try { fs.rmdirSync(p); } catch(e) {}
    }
});

console.log('Frontend refactored successfully.');
