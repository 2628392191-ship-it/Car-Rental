// ===================== 工具函数 =====================

async function api(url, options = {}) {
  const res = await fetch(url, {
    headers: { 'Content-Type': 'application/json', ...(options.headers || {}) },
    ...options,
  });
  if (res.status >= 500) throw new Error(`服务器错误 ${res.status}`);
  return res.json();
}

let _toastTimer = null;
function toast(msg, type = 'info') {
  const el = document.getElementById('toast');
  el.textContent = msg;
  el.className = `toast toast-${type} show`;
  clearTimeout(_toastTimer);
  _toastTimer = setTimeout(() => { el.className = 'toast'; }, 3000);
}

const _debounceMap = new Map();
function debounce(fn, delay) {
  return function (...args) {
    clearTimeout(_debounceMap.get(fn));
    _debounceMap.set(fn, setTimeout(() => fn.apply(this, args), delay));
  };
}

function fmtDate(val) {
  if (!val) return '—';
  const d = new Date(val);
  if (isNaN(d)) return val;
  return d.toLocaleString('zh-CN', { hour12: false }).replace(/\//g, '-');
}

function fmtMoney(val) {
  if (val == null) return '—';
  return '¥' + Number(val).toFixed(2);
}

function toISO(localStr) {
  if (!localStr) return null;
  return new Date(localStr).toISOString();
}

// ===================== 导航 =====================

const PAGE_TITLES = {
  dashboard: '控制台', stores: '门店管理', vehicles: '车辆管理',
  customers: '客户管理', orders: '订单管理', maintenances: '维保管理', admins: '员工管理',
};

function navigate(page) {
  document.querySelectorAll('.page').forEach(p => p.classList.remove('active'));
  document.querySelectorAll('.nav-item').forEach(n => n.classList.remove('active'));
  const pageEl = document.getElementById(`page-${page}`);
  if (pageEl) pageEl.classList.add('active');
  const navEl = document.querySelector(`.nav-item[data-page="${page}"]`);
  if (navEl) navEl.classList.add('active');
  document.getElementById('page-title').textContent = PAGE_TITLES[page] || page;
  const loaders = {
    dashboard: loadDashboard, stores: loadStores, vehicles: loadVehicles,
    customers: loadCustomers, orders: loadOrders, maintenances: loadMaintenances, admins: loadAdmins,
  };
  if (loaders[page]) loaders[page]();
}

function toggleSidebar() {
  document.getElementById('sidebar').classList.toggle('collapsed');
}

// ===================== 弹窗 =====================

let _activeModal = null;
function openModal(id) {
  closeModal();
  _activeModal = id;
  document.getElementById('modal-overlay').classList.add('show');
  document.getElementById(id).classList.add('show');
}
function closeModal() {
  if (_activeModal) {
    document.getElementById(_activeModal)?.classList.remove('show');
    _activeModal = null;
  }
  document.getElementById('modal-overlay').classList.remove('show');
}

// ===================== 分页 =====================

function renderPagination(containerId, total, pageNum, pageSize, onPage) {
  const el = document.getElementById(containerId);
  if (!el) return;
  const totalPages = Math.ceil(total / pageSize) || 1;
  let html = '';
  html += `<button ${pageNum <= 1 ? 'disabled' : ''} onclick="(${onPage})(${pageNum - 1})">‹</button>`;
  for (let i = 1; i <= totalPages; i++) {
    if (totalPages > 7 && Math.abs(i - pageNum) > 2 && i !== 1 && i !== totalPages) {
      if (i === 2 || i === totalPages - 1) html += '<span>…</span>';
      continue;
    }
    html += `<button class="${i === pageNum ? 'active' : ''}" onclick="(${onPage})(${i})">${i}</button>`;
  }
  html += `<button ${pageNum >= totalPages ? 'disabled' : ''} onclick="(${onPage})(${pageNum + 1})">›</button>`;
  html += `<span class="page-info">共 ${total} 条</span>`;
  el.innerHTML = html;
}

// ===================== 状态标签 =====================

function vehicleStatusTag(s) {
  const n = parseInt(s, 10);
  const map = { 0: ['空闲', 'green'], 1: ['租赁中', 'blue'], 2: ['维保中', 'orange'], 3: ['报废', 'red'] };
  const [label, color] = map[n] ?? ['未知(' + s + ')', 'gray'];
  return `<span class="tag tag-${color}">${label}</span>`;
}

function orderStatusTag(s) {
  const n = parseInt(s, 10);
  const map = { 0: ['待取车', 'orange'], 1: ['租赁中', 'blue'], 2: ['已完成', 'green'], 3: ['已取消', 'red'] };
  const [label, color] = map[n] ?? ['未知(' + s + ')', 'gray'];
  return `<span class="tag tag-${color}">${label}</span>`;
}

function customerStatusTag(s) {
  const map = { 1: ['正常', 'green'], 2: ['黑名单', 'red'] };
  const [label, color] = map[s] || ['未知', 'gray'];
  return `<span class="tag tag-${color}">${label}</span>`;
}

function adminRoleTag(r) {
  const map = { ADMIN: ['超管', 'purple'], MANAGER: ['店长', 'blue'], STAFF: ['店员', 'gray'] };
  const [label, color] = map[r] || [r, 'gray'];
  return `<span class="tag tag-${color}">${label}</span>`;
}

function adminStatusTag(s) {
  return s === 1
    ? '<span class="tag tag-green">在职</span>'
    : '<span class="tag tag-red">离职</span>';
}

function maintenanceTypeTag(t) {
  const map = { 1: ['日常保养', 'green'], 2: ['故障维修', 'orange'], 3: ['事故维修', 'red'] };
  const [label, color] = map[t] || ['未知', 'gray'];
  return `<span class="tag tag-${color}">${label}</span>`;
}

// ===================== 控制台 =====================

async function loadDashboard() {
  try {
    const [storesRes, vehiclesRes, ordersRes, customersRes] = await Promise.all([
      api('/api/stores?pageSize=1&status=1'),
      api('/api/vehicles?pageSize=1&status=0'),
      api('/api/orders/ongoing'),
      api('/api/customers?pageSize=1'),
    ]);
    document.getElementById('stat-stores').textContent =
      storesRes.code === 0 ? (storesRes.data.total ?? 0) : '—';
    document.getElementById('stat-vehicles').textContent =
      vehiclesRes.code === 0 ? (vehiclesRes.data.total ?? 0) : '—';
    const ongoingOrders = ordersRes.code === 0 ? (ordersRes.data || []) : [];
    document.getElementById('stat-orders').textContent = ongoingOrders.length;
    document.getElementById('stat-customers').textContent =
      customersRes.code === 0 ? (customersRes.data.total ?? 0) : '—';

    const tbody = document.getElementById('dashboard-orders-body');
    if (!ongoingOrders.length) {
      tbody.innerHTML = '<tr><td colspan="7" class="empty">暂无进行中的订单</td></tr>';
      return;
    }
    tbody.innerHTML = ongoingOrders.map(o => `
      <tr>
        <td>${o.orderSn}</td>
        <td>${o.customerId}</td>
        <td>${o.vehicleId}</td>
        <td>${fmtDate(o.startDate)}</td>
        <td>${fmtDate(o.endDate)}</td>
        <td>${fmtMoney(o.totalPrice)}</td>
        <td>${orderStatusTag(o.status)}</td>
      </tr>`).join('');
  } catch (e) {
    toast('控制台加载失败：' + e.message, 'error');
  }
}

// ===================== 门店管理 =====================

let _storesPage = 1;

async function loadStores(page = 1) {
  _storesPage = page;
  const status = document.getElementById('store-status-filter').value;
  const params = new URLSearchParams({ pageNum: page, pageSize: 10 });
  if (status) params.set('status', status);
  try {
    const res = await api(`/api/stores?${params}`);
    if (res.code !== 0) { toast(res.message || res.msg || '加载失败', 'error'); return; }
    const { records, total } = res.data;
    const tbody = document.getElementById('stores-body');
    if (!records.length) {
      tbody.innerHTML = '<tr><td colspan="6" class="empty">暂无数据</td></tr>';
    } else {
      tbody.innerHTML = records.map(s => `
        <tr>
          <td>${s.storeId}</td>
          <td>${s.storeName}</td>
          <td>${s.address}</td>
          <td>${s.phone}</td>
          <td>${s.status === 1 ? '<span class="tag tag-green">营业中</span>' : '<span class="tag tag-red">停业</span>'}</td>
          <td>
            <button class="btn btn-sm" onclick="openStoreModal(${s.storeId})">编辑</button>
            <button class="btn btn-sm btn-ghost" onclick="toggleStoreStatus(${s.storeId})">${s.status === 1 ? '停业' : '开业'}</button>
          </td>
        </tr>`).join('');
    }
    renderPagination('stores-pagination', total, page, 10, 'loadStores');
  } catch (e) {
    toast('门店加载失败：' + e.message, 'error');
  }
}

async function openStoreModal(storeId) {
  document.getElementById('store-edit-id').value = '';
  document.getElementById('store-name').value = '';
  document.getElementById('store-address').value = '';
  document.getElementById('store-phone').value = '';
  document.getElementById('store-status').value = '1';
  document.getElementById('modal-store-title').textContent = storeId ? '编辑门店' : '新增门店';
  if (storeId) {
    try {
      const res = await api(`/api/stores/${storeId}`);
      if (res.code !== 0) { toast(res.message || res.msg || '加载失败', 'error'); return; }
      const s = res.data;
      document.getElementById('store-edit-id').value = s.storeId;
      document.getElementById('store-name').value = s.storeName;
      document.getElementById('store-address').value = s.address;
      document.getElementById('store-phone').value = s.phone;
      document.getElementById('store-status').value = s.status;
    } catch (e) {
      toast('加载门店失败：' + e.message, 'error'); return;
    }
  }
  openModal('modal-store');
}

async function saveStore() {
  const id = document.getElementById('store-edit-id').value;
  const body = {
    storeName: document.getElementById('store-name').value.trim(),
    address: document.getElementById('store-address').value.trim(),
    phone: document.getElementById('store-phone').value.trim(),
    status: parseInt(document.getElementById('store-status').value),
  };
  if (!body.storeName || !body.address || !body.phone) { toast('请填写必填项', 'warn'); return; }
  try {
    const res = id
      ? await api(`/api/stores/${id}`, { method: 'PUT', body: JSON.stringify(body) })
      : await api('/api/stores', { method: 'POST', body: JSON.stringify(body) });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast(id ? '门店已更新' : '门店已创建', 'success');
    closeModal();
    loadStores(_storesPage);
  } catch (e) {
    toast('保存失败：' + e.message, 'error');
  }
}

async function toggleStoreStatus(storeId) {
  try {
    const res = await api(`/api/stores/${storeId}/toggle-status`, { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast('状态已更新', 'success');
    loadStores(_storesPage);
  } catch (e) {
    toast('操作失败：' + e.message, 'error');
  }
}

// ===================== 车辆管理 =====================

let _vehiclesPage = 1;

async function loadVehicles(page = 1) {
  _vehiclesPage = page;
  const keyword = document.getElementById('vehicle-keyword').value.trim();
  const status = document.getElementById('vehicle-status-filter').value;
  const params = new URLSearchParams({ pageNum: page, pageSize: 10 });
  if (keyword) params.set('keyword', keyword);
  if (status !== '') params.set('status', status);
  try {
    const res = await api(`/api/vehicles?${params}`);
    if (res.code !== 0) { toast(res.message || res.msg || '加载失败', 'error'); return; }
    const { records, total } = res.data;
    const tbody = document.getElementById('vehicles-body');
    if (!records.length) {
      tbody.innerHTML = '<tr><td colspan="8" class="empty">暂无数据</td></tr>';
    } else {
      tbody.innerHTML = records.map(v => {
        const st = parseInt(v.status, 10);
        let ops = '';
        if (st === 0) {
          // 空闲：可编辑 + 调度 + 送维保 + 报废
          ops = `
            <button class="btn btn-sm" onclick="openVehicleModal(${v.vehicleId})">编辑</button>
            <button class="btn btn-sm btn-ghost" onclick="transferVehicle(${v.vehicleId})">调度</button>
            <button class="btn btn-sm btn-ghost" onclick="setMaintenance(${v.vehicleId})">送维保</button>
            <button class="btn btn-sm btn-danger" onclick="scrapVehicle(${v.vehicleId})">报废</button>`;
        } else if (st === 1) {
          // 租赁中：仅查看，无操作
          ops = '<span style="color:#8c8c8c;font-size:12px">租赁中，无可用操作</span>';
        } else if (st === 2) {
          // 维保中：出厂恢复
          ops = `<button class="btn btn-sm btn-ghost" onclick="setAvailable(${v.vehicleId})">出厂恢复</button>`;
        } else if (st === 3) {
          // 已报废：无操作
          ops = '<span style="color:#8c8c8c;font-size:12px">—</span>';
        }
        return `
          <tr>
            <td>${v.vehicleId}</td>
            <td>${v.plateNumber}</td>
            <td>${v.brandModel}</td>
            <td>${v.vin}</td>
            <td>${v.currentMileage}</td>
            <td>${fmtMoney(v.dailyPrice)}</td>
            <td>${vehicleStatusTag(st)}</td>
            <td>${ops}</td>
          </tr>`;
      }).join('');
    }
    renderPagination('vehicles-pagination', total, page, 10, 'loadVehicles');
  } catch (e) {
    toast('车辆加载失败：' + e.message, 'error');
  }
}

async function openVehicleModal(vehicleId) {
  document.getElementById('vehicle-edit-id').value = '';
  document.getElementById('vehicle-plate').value = '';
  document.getElementById('vehicle-vin').value = '';
  document.getElementById('vehicle-brand').value = '';
  document.getElementById('vehicle-mileage').value = '0';
  document.getElementById('vehicle-price').value = '0';
  document.getElementById('vehicle-store-id').value = '1';
  document.getElementById('vehicle-status').value = '0';
  document.getElementById('modal-vehicle-title').textContent = vehicleId ? '编辑车辆' : '新增车辆';
  if (vehicleId) {
    try {
      const res = await api(`/api/vehicles/${vehicleId}`);
      if (res.code !== 0) { toast(res.message || res.msg || '加载失败', 'error'); return; }
      const v = res.data;
      document.getElementById('vehicle-edit-id').value = v.vehicleId;
      document.getElementById('vehicle-plate').value = v.plateNumber;
      document.getElementById('vehicle-vin').value = v.vin;
      document.getElementById('vehicle-brand').value = v.brandModel;
      document.getElementById('vehicle-mileage').value = v.currentMileage;
      document.getElementById('vehicle-price').value = v.dailyPrice;
      document.getElementById('vehicle-store-id').value = v.currentStoreId;
      document.getElementById('vehicle-status').value = v.status;
    } catch (e) {
      toast('加载车辆失败：' + e.message, 'error'); return;
    }
  }
  openModal('modal-vehicle');
}

async function saveVehicle() {
  const id = document.getElementById('vehicle-edit-id').value;
  const body = {
    plateNumber: document.getElementById('vehicle-plate').value.trim(),
    vin: document.getElementById('vehicle-vin').value.trim(),
    brandModel: document.getElementById('vehicle-brand').value.trim(),
    currentMileage: parseInt(document.getElementById('vehicle-mileage').value) || 0,
    dailyPrice: parseFloat(document.getElementById('vehicle-price').value) || 0,
    currentStoreId: parseInt(document.getElementById('vehicle-store-id').value),
    status: parseInt(document.getElementById('vehicle-status').value),
  };
  if (!body.plateNumber || !body.vin || !body.brandModel || !body.currentStoreId) {
    toast('请填写必填项', 'warn'); return;
  }
  try {
    const res = id
      ? await api(`/api/vehicles/${id}`, { method: 'PUT', body: JSON.stringify(body) })
      : await api('/api/vehicles', { method: 'POST', body: JSON.stringify(body) });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast(id ? '车辆已更新' : '车辆已创建', 'success');
    closeModal();
    loadVehicles(_vehiclesPage);
  } catch (e) {
    toast('保存失败：' + e.message, 'error');
  }
}

async function transferVehicle(vehicleId) {
  const targetStoreId = prompt('请输入目标门店ID：');
  if (!targetStoreId) return;
  try {
    const res = await api(`/api/vehicles/${vehicleId}/transfer?targetStoreId=${targetStoreId}`, { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || res.msg || '调度失败', 'error'); return; }
    toast('调度成功', 'success');
    loadVehicles(_vehiclesPage);
  } catch (e) {
    toast('调度失败：' + e.message, 'error');
  }
}

async function scrapVehicle(vehicleId) {
  if (!confirm('确认报废该车辆？此操作不可撤销。')) return;
  try {
    const res = await api(`/api/vehicles/${vehicleId}/scrap`, { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || res.msg || '报废失败', 'error'); return; }
    toast('车辆已报废', 'success');
    loadVehicles(_vehiclesPage);
  } catch (e) {
    toast('报废失败：' + e.message, 'error');
  }
}

async function setMaintenance(vehicleId) {
  if (!confirm('确认将该车辆送入维保？')) return;
  try {
    const res = await api(`/api/vehicles/${vehicleId}/status?status=2`, { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast('车辆已进入维保状态', 'success');
    loadVehicles(_vehiclesPage);
  } catch (e) {
    toast('操作失败：' + e.message, 'error');
  }
}

async function setAvailable(vehicleId) {
  if (!confirm('确认将该车辆恢复为空闲状态？')) return;
  try {
    const res = await api(`/api/vehicles/${vehicleId}/status?status=0`, { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast('车辆已恢复空闲', 'success');
    loadVehicles(_vehiclesPage);
  } catch (e) {
    toast('操作失败：' + e.message, 'error');
  }
}

// ===================== 客户管理 =====================

let _customersPage = 1;

async function loadCustomers(page = 1) {
  _customersPage = page;
  const keyword = document.getElementById('customer-keyword').value.trim();
  const status = document.getElementById('customer-status-filter').value;
  const params = new URLSearchParams({ pageNum: page, pageSize: 10 });
  if (keyword) params.set('keyword', keyword);
  if (status !== '') params.set('status', status);
  try {
    const res = await api(`/api/customers?${params}`);
    if (res.code !== 0) { toast(res.message || res.msg || '加载失败', 'error'); return; }
    const { records, total } = res.data;
    const tbody = document.getElementById('customers-body');
    if (!records.length) {
      tbody.innerHTML = '<tr><td colspan="7" class="empty">暂无数据</td></tr>';
    } else {
      tbody.innerHTML = records.map(c => `
        <tr>
          <td>${c.customerId}</td>
          <td>${c.name}</td>
          <td>${c.phone}</td>
          <td>${c.idCard}</td>
          <td>${c.driverLicense}</td>
          <td>${customerStatusTag(c.status)}</td>
          <td>
            <button class="btn btn-sm" onclick="openCustomerModal(${c.customerId})">编辑</button>
            ${c.status === 2
              ? `<button class="btn btn-sm btn-ghost" onclick="removeBlacklist(${c.customerId})">移出黑名单</button>`
              : `<button class="btn btn-sm btn-danger" onclick="addBlacklist(${c.customerId})">加入黑名单</button>`
            }
          </td>
        </tr>`).join('');
    }
    renderPagination('customers-pagination', total, page, 10, 'loadCustomers');
  } catch (e) {
    toast('客户加载失败：' + e.message, 'error');
  }
}

async function openCustomerModal(customerId) {
  document.getElementById('customer-edit-id').value = '';
  document.getElementById('customer-name').value = '';
  document.getElementById('customer-phone').value = '';
  document.getElementById('customer-idcard').value = '';
  document.getElementById('customer-license').value = '';
  document.getElementById('customer-status').value = '1';
  document.getElementById('modal-customer-title').textContent = customerId ? '编辑客户' : '新增客户';
  if (customerId) {
    try {
      const res = await api(`/api/customers/${customerId}`);
      if (res.code !== 0) { toast(res.message || res.msg || '加载失败', 'error'); return; }
      const c = res.data;
      document.getElementById('customer-edit-id').value = c.customerId;
      document.getElementById('customer-name').value = c.name;
      document.getElementById('customer-phone').value = c.phone;
      document.getElementById('customer-idcard').value = c.idCard;
      document.getElementById('customer-license').value = c.driverLicense;
      document.getElementById('customer-status').value = c.status;
    } catch (e) {
      toast('加载客户失败：' + e.message, 'error'); return;
    }
  }
  openModal('modal-customer');
}

async function saveCustomer() {
  const id = document.getElementById('customer-edit-id').value;
  const body = {
    name: document.getElementById('customer-name').value.trim(),
    phone: document.getElementById('customer-phone').value.trim(),
    idCard: document.getElementById('customer-idcard').value.trim(),
    driverLicense: document.getElementById('customer-license').value.trim(),
    status: parseInt(document.getElementById('customer-status').value),
  };
  if (!body.name || !body.phone || !body.idCard || !body.driverLicense) {
    toast('请填写必填项', 'warn'); return;
  }
  try {
    const res = id
      ? await api(`/api/customers/${id}`, { method: 'PUT', body: JSON.stringify(body) })
      : await api('/api/customers', { method: 'POST', body: JSON.stringify(body) });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast(id ? '客户已更新' : '客户已创建', 'success');
    closeModal();
    loadCustomers(_customersPage);
  } catch (e) {
    toast('保存失败：' + e.message, 'error');
  }
}

async function addBlacklist(customerId) {
  const reason = prompt('请输入加入黑名单的原因：');
  if (reason === null) return;
  try {
    const res = await api(`/api/customers/${customerId}/blacklist?reason=${encodeURIComponent(reason || '无')}`, { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast('已加入黑名单', 'success');
    loadCustomers(_customersPage);
  } catch (e) {
    toast('操作失败：' + e.message, 'error');
  }
}

async function removeBlacklist(customerId) {
  if (!confirm('确认将该客户移出黑名单？')) return;
  try {
    const res = await api(`/api/customers/${customerId}/blacklist`, { method: 'DELETE' });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast('已移出黑名单', 'success');
    loadCustomers(_customersPage);
  } catch (e) {
    toast('操作失败：' + e.message, 'error');
  }
}

// ===================== 订单管理 =====================

let _ordersPage = 1;

async function loadOrders(page = 1) {
  _ordersPage = page;
  const status = document.getElementById('order-status-filter').value;
  const params = new URLSearchParams({ pageNum: page, pageSize: 10 });
  if (status !== '') params.set('status', status);
  try {
    const res = await api(`/api/orders?${params}`);
    if (res.code !== 0) { toast(res.message || res.msg || '加载失败', 'error'); return; }
    const { records, total } = res.data;
    const tbody = document.getElementById('orders-body');
    if (!records.length) {
      tbody.innerHTML = '<tr><td colspan="9" class="empty">暂无数据</td></tr>';
    } else {
      tbody.innerHTML = records.map(o => {
        const s = parseInt(o.status, 10);
        let ops = '';
        if (s === 0) {
          // 待取车：可取车、可取消
          ops = `
            <button class="btn btn-sm btn-success" onclick="pickupOrder(${o.orderId})">✓ 取车</button>
            <button class="btn btn-sm btn-danger" onclick="cancelOrder(${o.orderId})">✕ 取消</button>`;
        } else if (s === 1) {
          // 租赁中：只能还车
          ops = `<button class="btn btn-sm btn-primary" onclick="openReturnModal(${o.orderId})">↩ 还车</button>`;
        } else if (s === 2) {
          // 已完成：无操作
          ops = '<span style="color:#8c8c8c;font-size:12px">—</span>';
        } else if (s === 3) {
          // 已取消：无操作
          ops = '<span style="color:#8c8c8c;font-size:12px">—</span>';
        }
        return `
          <tr>
            <td>${o.orderSn}</td>
            <td>${o.customerId}</td>
            <td>${o.vehicleId}</td>
            <td>${fmtDate(o.startDate)}</td>
            <td>${fmtDate(o.endDate)}</td>
            <td>${fmtMoney(o.totalPrice)}</td>
            <td>${o.actualPay != null ? fmtMoney(o.actualPay) : '—'}</td>
            <td>${orderStatusTag(s)}</td>
            <td>${ops}</td>
          </tr>`;
      }).join('');
    }
    renderPagination('orders-pagination', total, page, 10, 'loadOrders');
  } catch (e) {
    toast('订单加载失败：' + e.message, 'error');
  }
}

function openOrderModal() {
  document.getElementById('order-customer-id').value = '';
  document.getElementById('order-vehicle-id').value = '';
  document.getElementById('order-pickup-store').value = '';
  document.getElementById('order-return-store').value = '';
  document.getElementById('order-start').value = '';
  document.getElementById('order-end').value = '';
  openModal('modal-order');
}

async function saveOrder() {
  const customerId = parseInt(document.getElementById('order-customer-id').value);
  const vehicleId = parseInt(document.getElementById('order-vehicle-id').value);
  const pickupStoreId = parseInt(document.getElementById('order-pickup-store').value);
  const returnStoreId = parseInt(document.getElementById('order-return-store').value);
  const startDate = document.getElementById('order-start').value;
  const endDate = document.getElementById('order-end').value;
  if (!customerId || !vehicleId || !pickupStoreId || !returnStoreId || !startDate || !endDate) {
    toast('请填写所有必填项', 'warn'); return;
  }
  const body = {
    customerId, vehicleId, pickupStoreId, returnStoreId,
    startDate: toISO(startDate),
    endDate: toISO(endDate),
  };
  try {
    const res = await api('/api/orders', { method: 'POST', body: JSON.stringify(body) });
    if (res.code !== 0) { toast(res.message || res.msg || '创建失败', 'error'); return; }
    toast('订单已创建', 'success');
    closeModal();
    loadOrders(_ordersPage);
  } catch (e) {
    toast('创建失败：' + e.message, 'error');
  }
}

async function pickupOrder(orderId) {
  if (!confirm('确认取车？')) return;
  try {
    const res = await api(`/api/orders/${orderId}/pickup`, { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast('取车成功', 'success');
    // 重置筛选为全部，确保租赁中订单可见
    document.getElementById('order-status-filter').value = '';
    loadOrders(1);
  } catch (e) {
    toast('操作失败：' + e.message, 'error');
  }
}

function openReturnModal(orderId) {
  document.getElementById('return-order-id').value = orderId;
  document.getElementById('return-store-id').value = '';
  document.getElementById('return-date').value = '';
  document.getElementById('return-mileage').value = '';
  document.getElementById('return-extra-fee').value = '0';
  document.getElementById('return-remark').value = '';
  openModal('modal-return');
}

async function saveReturn() {
  const orderId = parseInt(document.getElementById('return-order-id').value);
  const realReturnStoreId = parseInt(document.getElementById('return-store-id').value);
  const realReturnDate = document.getElementById('return-date').value;
  const currentMileage = parseInt(document.getElementById('return-mileage').value);
  const extraFeeVal = document.getElementById('return-extra-fee').value;
  const remark = document.getElementById('return-remark').value.trim();
  if (!realReturnStoreId || !realReturnDate || !currentMileage) {
    toast('请填写必填项', 'warn'); return;
  }
  const body = {
    orderId,
    realReturnStoreId,
    realReturnDate: toISO(realReturnDate),
    currentMileage,
    extraFee: extraFeeVal ? parseFloat(extraFeeVal) : null,
    remark: remark || null,
  };
  try {
    const res = await api('/api/orders/return', { method: 'PUT', body: JSON.stringify(body) });
    if (res.code !== 0) { toast(res.message || res.msg || '还车失败', 'error'); return; }
    toast('还车成功', 'success');
    closeModal();
    // 重置筛选为全部，确保已完成订单可见
    document.getElementById('order-status-filter').value = '';
    loadOrders(1);
  } catch (e) {
    toast('还车失败：' + e.message, 'error');
  }
}

async function cancelOrder(orderId) {
  const reason = prompt('请输入取消原因：');
  if (reason === null) return;
  try {
    const res = await api(`/api/orders/${orderId}/cancel?reason=${encodeURIComponent(reason || '无')}`, { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || res.msg || '取消失败', 'error'); return; }
    toast('订单已取消', 'success');
    // 重置筛选为全部，确保已取消订单可见
    document.getElementById('order-status-filter').value = '';
    loadOrders(1);
  } catch (e) {
    toast('取消失败：' + e.message, 'error');
  }
}

// ===================== 维保管理 =====================

let _maintenancesPage = 1;

async function loadMaintenances(page = 1) {
  _maintenancesPage = page;
  const type = document.getElementById('maintenance-type-filter').value;
  const completed = document.getElementById('maintenance-completed-filter').value;
  const params = new URLSearchParams({ pageNum: page, pageSize: 10 });
  if (type) params.set('type', type);
  if (completed !== '') params.set('completed', completed);
  try {
    const res = await api(`/api/maintenances?${params}`);
    if (res.code !== 0) { toast(res.message || res.msg || '加载失败', 'error'); return; }
    const { records, total } = res.data;
    const tbody = document.getElementById('maintenances-body');
    if (!records.length) {
      tbody.innerHTML = '<tr><td colspan="8" class="empty">暂无数据</td></tr>';
    } else {
      tbody.innerHTML = records.map(m => `
        <tr>
          <td>${m.recordId}</td>
          <td>${m.vehicleId}</td>
          <td>${maintenanceTypeTag(m.type)}</td>
          <td>${fmtDate(m.startDate)}</td>
          <td>${m.endDate ? fmtDate(m.endDate) : '<span class="tag tag-orange">进行中</span>'}</td>
          <td>${m.endDate ? fmtMoney(m.cost) : '—'}</td>
          <td>${m.handlerAdminId}</td>
          <td>
            ${!m.endDate
              ? `<button class="btn btn-sm btn-ghost" onclick="openCompleteMaintModal(${m.recordId})">完成维保</button>`
              : '<span class="tag tag-green">已完成</span>'
            }
          </td>
        </tr>`).join('');
    }
    renderPagination('maintenances-pagination', total, page, 10, 'loadMaintenances');
  } catch (e) {
    toast('维保加载失败：' + e.message, 'error');
  }
}

function openMaintenanceModal() {
  document.getElementById('maint-vehicle-id').value = '';
  document.getElementById('maint-type').value = '1';
  document.getElementById('maint-start').value = '';
  document.getElementById('maint-handler').value = '';
  openModal('modal-maintenance');
}

async function saveMaintenance() {
  const vehicleId = parseInt(document.getElementById('maint-vehicle-id').value);
  const type = parseInt(document.getElementById('maint-type').value);
  const startDate = document.getElementById('maint-start').value;
  const handlerAdminId = parseInt(document.getElementById('maint-handler').value);
  if (!vehicleId || !startDate || !handlerAdminId) { toast('请填写必填项', 'warn'); return; }
  const body = { vehicleId, type, startDate: toISO(startDate), handlerAdminId };
  try {
    const res = await api('/api/maintenances', { method: 'POST', body: JSON.stringify(body) });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast('维保记录已创建', 'success');
    closeModal();
    loadMaintenances(_maintenancesPage);
  } catch (e) {
    toast('保存失败：' + e.message, 'error');
  }
}

function openCompleteMaintModal(recordId) {
  document.getElementById('complete-maint-id').value = recordId;
  document.getElementById('complete-maint-end').value = '';
  document.getElementById('complete-maint-cost').value = '0';
  openModal('modal-complete-maint');
}

async function completeMaintenance() {
  const recordId = document.getElementById('complete-maint-id').value;
  const endDate = document.getElementById('complete-maint-end').value;
  const cost = parseFloat(document.getElementById('complete-maint-cost').value) || 0;
  if (!endDate) { toast('请填写出厂时间', 'warn'); return; }
  const params = new URLSearchParams({ endDate: toISO(endDate), cost });
  try {
    const res = await api(`/api/maintenances/${recordId}/complete?${params}`, { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast('维保已完成', 'success');
    closeModal();
    loadMaintenances(_maintenancesPage);
  } catch (e) {
    toast('操作失败：' + e.message, 'error');
  }
}

// ===================== 员工管理 =====================

let _adminsPage = 1;

async function loadAdmins(page = 1) {
  _adminsPage = page;
  const role = document.getElementById('admin-role-filter').value;
  const status = document.getElementById('admin-status-filter').value;
  const params = new URLSearchParams({ pageNum: page, pageSize: 10 });
  if (role) params.set('role', role);
  if (status !== '') params.set('status', status);
  try {
    const res = await api(`/api/admins?${params}`);
    if (res.code !== 0) { toast(res.message || res.msg || '加载失败', 'error'); return; }
    const { records, total } = res.data;
    const tbody = document.getElementById('admins-body');
    if (!records.length) {
      tbody.innerHTML = '<tr><td colspan="7" class="empty">暂无数据</td></tr>';
    } else {
      tbody.innerHTML = records.map(a => `
        <tr>
          <td>${a.adminId}</td>
          <td>${a.username}</td>
          <td>${a.realName}</td>
          <td>${adminRoleTag(a.role)}</td>
          <td>${a.storeId ?? '—'}</td>
          <td>${adminStatusTag(a.status)}</td>
          <td>
            <button class="btn btn-sm" onclick="openAdminModal(${a.adminId})">编辑</button>
            <button class="btn btn-sm btn-ghost" onclick="toggleAdminStatus(${a.adminId})">${a.status === 1 ? '离职' : '复职'}</button>
          </td>
        </tr>`).join('');
    }
    renderPagination('admins-pagination', total, page, 10, 'loadAdmins');
  } catch (e) {
    toast('员工加载失败：' + e.message, 'error');
  }
}

async function openAdminModal(adminId) {
  document.getElementById('admin-edit-id').value = '';
  document.getElementById('admin-username').value = '';
  document.getElementById('admin-password').value = '';
  document.getElementById('admin-realname').value = '';
  document.getElementById('admin-role').value = 'STAFF';
  document.getElementById('admin-store-id').value = '';
  document.getElementById('admin-status').value = '1';
  document.getElementById('modal-admin-title').textContent = adminId ? '编辑员工' : '新增员工';
  if (adminId) {
    try {
      const res = await api(`/api/admins/${adminId}`);
      if (res.code !== 0) { toast(res.message || res.msg || '加载失败', 'error'); return; }
      const a = res.data;
      document.getElementById('admin-edit-id').value = a.adminId;
      document.getElementById('admin-username').value = a.username;
      document.getElementById('admin-realname').value = a.realName;
      document.getElementById('admin-role').value = a.role;
      document.getElementById('admin-store-id').value = a.storeId ?? '';
      document.getElementById('admin-status').value = a.status;
    } catch (e) {
      toast('加载员工失败：' + e.message, 'error'); return;
    }
  }
  openModal('modal-admin');
}

async function saveAdmin() {
  const id = document.getElementById('admin-edit-id').value;
  const password = document.getElementById('admin-password').value;
  if (!id && !password) { toast('新增员工必须填写密码', 'warn'); return; }
  const storeIdVal = document.getElementById('admin-store-id').value;
  const body = {
    username: document.getElementById('admin-username').value.trim(),
    password: password || undefined,
    realName: document.getElementById('admin-realname').value.trim(),
    role: document.getElementById('admin-role').value,
    storeId: storeIdVal ? parseInt(storeIdVal) : null,
    status: parseInt(document.getElementById('admin-status').value),
  };
  if (!body.username || !body.realName) { toast('请填写必填项', 'warn'); return; }
  try {
    const res = id
      ? await api(`/api/admins/${id}`, { method: 'PUT', body: JSON.stringify(body) })
      : await api('/api/admins', { method: 'POST', body: JSON.stringify(body) });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast(id ? '员工已更新' : '员工已创建', 'success');
    closeModal();
    loadAdmins(_adminsPage);
  } catch (e) {
    toast('保存失败：' + e.message, 'error');
  }
}

async function toggleAdminStatus(adminId) {
  try {
    const res = await api(`/api/admins/${adminId}/toggle-status`, { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || res.msg || '操作失败', 'error'); return; }
    toast('状态已更新', 'success');
    loadAdmins(_adminsPage);
  } catch (e) {
    toast('操作失败：' + e.message, 'error');
  }
}

// ===================== 初始化 =====================

document.addEventListener('DOMContentLoaded', () => {
  // 检测 API 连通性
  api('/api/stores?pageSize=1').then(() => {
    document.getElementById('status-dot').style.background = '#10b981';
    document.getElementById('status-dot').title = '已连接';
  }).catch(() => {
    document.getElementById('status-dot').style.background = '#ef4444';
    document.getElementById('status-dot').title = '连接失败';
  });

  navigate('dashboard');
});
