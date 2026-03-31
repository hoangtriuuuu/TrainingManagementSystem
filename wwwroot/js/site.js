// Auto-dismiss alerts after 5 seconds
document.addEventListener('DOMContentLoaded', function () {
    setTimeout(function () {
        document.querySelectorAll('.alert.alert-dismissible').forEach(function (el) {
            const bsAlert = new bootstrap.Alert(el);
            bsAlert.close();
        });
    }, 5000);

    // Module/Lesson dynamic add/remove
    let moduleCount = document.querySelectorAll('.module-block').length;

    window.addModule = function () {
        const container = document.getElementById('modules-container');
        const idx = moduleCount++;
        const div = document.createElement('div');
        div.className = 'module-block card mb-3';
        div.innerHTML = `
        <div class="card-header d-flex align-items-center justify-content-between">
            <span class="fw-600"><i class="fa-solid fa-folder me-2 text-primary"></i>Module ${idx + 1}</span>
            <button type="button" class="btn btn-sm btn-outline-danger" onclick="removeModule(this)"><i class="fa-solid fa-trash"></i></button>
        </div>
        <div class="card-body">
            <div class="row g-3 mb-3">
                <div class="col-12">
                    <label class="form-label">Tên module <span class="text-danger">*</span></label>
                    <input type="text" class="form-control" name="Modules[${idx}].Title" required placeholder="Nhập tên module..." />
                </div>
                <div class="col-12">
                    <label class="form-label">Mô tả</label>
                    <input type="text" class="form-control" name="Modules[${idx}].Description" placeholder="Mô tả ngắn..." />
                </div>
                <input type="hidden" name="Modules[${idx}].Order" value="${idx + 1}" />
            </div>
            <div class="lessons-container" id="lessons-${idx}"></div>
            <button type="button" class="btn btn-sm btn-outline-primary" onclick="addLesson(${idx})">
                <i class="fa-solid fa-plus me-1"></i>Thêm bài học
            </button>
        </div>`;
        container.appendChild(div);
    };

    window.removeModule = function (btn) {
        btn.closest('.module-block').remove();
    };

    window.addLesson = function (moduleIdx) {
        const container = document.getElementById(`lessons-${moduleIdx}`);
        const lessonIdx = container.querySelectorAll('.lesson-block').length;
        const div = document.createElement('div');
        div.className = 'lesson-block bg-surface border rounded p-3 mb-2';
        div.innerHTML = `
        <div class="d-flex align-items-center justify-content-between mb-2">
            <span class="text-sm fw-600 text-primary">Bài ${lessonIdx + 1}</span>
            <button type="button" class="btn btn-xs btn-outline-danger" onclick="this.closest('.lesson-block').remove()"><i class="fa-solid fa-times"></i></button>
        </div>
        <div class="row g-2">
            <div class="col-md-6">
                <input type="text" class="form-control form-control-sm" name="Modules[${moduleIdx}].Lessons[${lessonIdx}].Title" placeholder="Tên bài học *" required />
            </div>
            <div class="col-md-3">
                <input type="number" class="form-control form-control-sm" name="Modules[${moduleIdx}].Lessons[${lessonIdx}].DurationMinutes" placeholder="Phút" value="30" min="1" />
            </div>
            <div class="col-md-3">
                <select class="form-select form-select-sm" name="Modules[${moduleIdx}].Lessons[${lessonIdx}].IsMandatory">
                    <option value="true">Bắt buộc</option>
                    <option value="false">Tùy chọn</option>
                </select>
            </div>
            <div class="col-12">
                <input type="text" class="form-control form-control-sm" name="Modules[${moduleIdx}].Lessons[${lessonIdx}].Content" placeholder="Mô tả / nội dung bài học" />
            </div>
            <div class="col-12">
                <input type="text" class="form-control form-control-sm" name="Modules[${moduleIdx}].Lessons[${lessonIdx}].VideoUrl" placeholder="Link video (YouTube, ...)" />
            </div>
            <input type="hidden" name="Modules[${moduleIdx}].Lessons[${lessonIdx}].Order" value="${lessonIdx + 1}" />
        </div>`;
        container.appendChild(div);
    };

    // Confirm modals
    document.querySelectorAll('[data-confirm]').forEach(function (el) {
        el.addEventListener('click', function (e) {
            if (!confirm(this.dataset.confirm)) e.preventDefault();
        });
    });
});

// ── Sidebar toggle for mobile/tablet ──────────────────────────────────
window.toggleSidebar = function () {
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('sidebarOverlay');
    if (!sidebar) return;
    sidebar.classList.toggle('open');
    if (overlay) overlay.classList.toggle('d-none');
};
window.closeSidebar = function () {
    document.getElementById('sidebar')?.classList.remove('open');
    document.getElementById('sidebarOverlay')?.classList.add('d-none');
};
// Auto-close sidebar on resize to desktop
window.addEventListener('resize', function () {
    if (window.innerWidth >= 992) closeSidebar();
});
