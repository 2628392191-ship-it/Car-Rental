/* ===== 全局状态 ===== */
let currentUser = JSON.parse(localStorage.getItem('c_user') || 'null');
let currentVehicle = null;
let currentOrder = null;
let selectedCoupon = null;
let _reviewOrderId = null;
let _currentRating = 5;
let _currentPayOrderId = null;
let _backTarget = 'home';

/* ===== 工具函数 ===== */
async function api(url, options = {}) {
  const res = await fetch('/api' + url, {
    headers: { 'Content-Type': 'application/json', ...(options.headers || {}) },
    ...options,
  });
  return res.json();
}

function toast(msg, type = 'info') {
  const el = document.getElementById('c-toast');
  el.textContent = msg;
  el.className = 'c-toast show ' + type;
  clearTimeout(el._t);
  el._t = setTimeout(() => { el.className = 'c-toast'; }, 2000);
}

function fmtDate(str) {
  if (!str) return '';
  return String(str).slice(0, 16).replace('T', ' ');
}

function toISO(val) {
  if (!val) return '';
  return val.includes('T') ? val + ':00' : val;
}

/* ===== 登录注册 ===== */
function switchAuthTab(type) {
  const isLogin = type === 'login';
  document.getElementById('form-login').style.display = isLogin ? '' : 'none';
  document.getElementById('form-register').style.display = isLogin ? 'none' : '';
  document.getElementById('tab-login-btn').classList.toggle('active', isLogin);
  document.getElementById('tab-reg-btn').classList.toggle('active', !isLogin);
}

async function doLogin() {
  const phone = document.getElementById('login-phone').value.trim();
  const password = document.getElementById('login-pwd').value;
  if (!phone || !password) { toast('请填写手机号和密码', 'error'); return; }
  const btn = document.getElementById('btn-login');
  btn.disabled = true;
  try {
    const res = await api('/c/users/login', {
      method: 'POST',
      body: JSON.stringify({ phone, password }),
    });
    if (res.code !== 0) { toast(res.message || '登录失败', 'error'); return; }
    currentUser = res.data;
    localStorage.setItem('c_user', JSON.stringify(currentUser));
    document.getElementById('page-login').classList.remove('active');
    document.getElementById('page-login').style.display = 'none';
    document.getElementById('app').style.display = '';
    initApp();
  } catch (e) {
    toast('网络错误', 'error');
  } finally {
    btn.disabled = false;
  }
}

async function doRegister() {
  const phone = document.getElementById('reg-phone').value.trim();
  const nickname = document.getElementById('reg-nickname').value.trim();
  const password = document.getElementById('reg-pwd').value;
  const password2 = document.getElementById('reg-pwd2').value;
  if (!phone || !password) { toast('请填写手机号和密码', 'error'); return; }
  if (password !== password2) { toast('两次密码不一致', 'error'); return; }
  if (password.length < 6) { toast('密码至少6位', 'error'); return; }
  const btn = document.getElementById('btn-register');
  btn.disabled = true;
  try {
    const res = await api('/c/users/register', {
      method: 'POST',
      body: JSON.stringify({ phone, nickname, password }),
    });
    if (res.code !== 0) { toast(res.message || '注册失败', 'error'); return; }
    currentUser = res.data;
    localStorage.setItem('c_user', JSON.stringify(currentUser));
    document.getElementById('page-login').classList.remove('active');
    document.getElementById('page-login').style.display = 'none';
    document.getElementById('app').style.display = '';
    initApp();
  } catch (e) {
    toast('网络错误', 'error');
  } finally {
    btn.disabled = false;
  }
}

function doLogout() {
  localStorage.removeItem('c_user');
  location.reload();
}

/* ===== 页面导航 ===== */
const PAGE_TITLES = {
  home: '首页', orders: '我的订单', mine: '个人中心',
  'vehicle-detail': '车辆详情', book: '预订', pay: '支付',
  'order-detail': '订单详情', review: '写评价',
  verification: '实名认证', coupons: '优惠券',
  favorites: '我的收藏', profile: '修改资料',
};
const TOP_PAGES = ['home', 'orders', 'mine'];

function showPage(name) {
  document.querySelectorAll('.pg').forEach(p => p.classList.remove('active'));
  const pg = document.getElementById('pg-' + name);
  if (pg) pg.classList.add('active');

  document.getElementById('header-title').textContent = PAGE_TITLES[name] || name;
  const backBtn = document.getElementById('back-btn');
  const headerRight = document.getElementById('header-right');
  if (TOP_PAGES.includes(name)) {
    backBtn.style.display = 'none';
    headerRight.style.display = '';
  } else {
    backBtn.style.display = '';
    headerRight.style.display = 'none';
  }

  // 页面进入时的数据加载
  if (name === 'orders') loadOrders('');
  if (name === 'mine') loadMine();
  if (name === 'verification') loadVerification();
  if (name === 'coupons') {
    // 如果是从下单页进入，切换到我的券
    switchCouponTab(document.querySelector('.coupon-tab[data-type="mine"]'));
  }
  if (name === 'favorites') loadFavorites();
  if (name === 'profile') loadProfile();
}

function goBack() {
  showPage(_backTarget);
  // 同步底部导航
  if (TOP_PAGES.includes(_backTarget)) {
    document.querySelectorAll('.bottom-nav .nav-item').forEach(n => {
      n.classList.toggle('active', n.dataset.pg === _backTarget);
    });
  }
}

function switchNav(el, pg) {
  document.querySelectorAll('.bottom-nav .nav-item').forEach(n => n.classList.remove('active'));
  el.classList.add('active');
  _backTarget = pg;
  showPage(pg);
}

/* ===== 首页 ===== */
async function initApp() {
  // 填充个人中心基本信息
  if (currentUser) {
    const nameEl = document.getElementById('mine-name');
    const phoneEl = document.getElementById('mine-phone');
    if (nameEl) nameEl.textContent = currentUser.nickname || currentUser.phone || '';
    if (phoneEl) phoneEl.textContent = currentUser.phone || '';
  }

  // 加载门店列表
  try {
    const res = await api('/stores?pageNum=1&pageSize=100');
    if (res.code === 0) {
      const stores = res.data.records || res.data.items || res.data || [];
      const sel = document.getElementById('home-store-select');
      sel.innerHTML = '<option value="">-- 请选择门店 --</option>';
      stores.forEach(s => {
        const opt = document.createElement('option');
        opt.value = s.storeId;
        opt.textContent = s.storeName;
        sel.appendChild(opt);
      });
    }
  } catch (e) { /* ignore */ }

  // 检查认证状态
  if (currentUser) {
    const verifyTip = document.getElementById('verify-tip');
    if (!currentUser.isVerified) {
      verifyTip.style.display = '';
    } else {
      verifyTip.style.display = 'none';
    }
  }

  showPage('home');
}

async function onStoreChange() {
  const storeId = document.getElementById('home-store-select').value;
  const listEl = document.getElementById('vehicle-list');
  const titleEl = document.getElementById('vehicle-section-title');
  if (!storeId) {
    listEl.innerHTML = '';
    titleEl.style.display = 'none';
    return;
  }
  titleEl.style.display = '';
  listEl.innerHTML = '<div style="text-align:center;padding:32px;color:#8c8c8c">加载中…</div>';
  try {
    const res = await api('/vehicles/store/' + storeId + '/available');
    if (res.code !== 0) { toast(res.message || '加载失败', 'error'); listEl.innerHTML = ''; return; }
    const vehicles = res.data || [];
    if (!vehicles.length) {
      listEl.innerHTML = '<div style="text-align:center;padding:32px;color:#8c8c8c">暂无可用车辆</div>';
      return;
    }
    listEl.innerHTML = vehicles.map(v => `
      <div class="vehicle-card" onclick="showVehicleDetail(${v.vehicleId})">
        <div class="vc-icon">
          <svg width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="#6366f1" stroke-width="1.5">
            <rect x="1" y="3" width="15" height="13" rx="2"/><path d="M16 8h4l3 5v3h-7V8z"/>
            <circle cx="5.5" cy="18.5" r="2.5"/><circle cx="18.5" cy="18.5" r="2.5"/>
          </svg>
        </div>
        <div class="vc-info">
          <div class="vc-name">${v.brandModel || ''}</div>
          <div class="vc-plate">${v.plateNumber || ''}</div>
          <div class="vc-price">¥${v.dailyPrice || v.pricePerDay || 0}<span style="font-size:12px;color:#8c8c8c">/天</span></div>
        </div>
        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#bbb" stroke-width="2"><polyline points="9 18 15 12 9 6"/></svg>
      </div>
    `).join('');
  } catch (e) {
    toast('网络错误', 'error');
    listEl.innerHTML = '';
  }
}

/* ===== 车辆详情 ===== */
async function showVehicleDetail(vehicleId) {
  _backTarget = 'home';
  showPage('vehicle-detail');
  try {
    const [vRes, reviewRes, ratingRes] = await Promise.all([
      api('/vehicles/' + vehicleId),
      api('/c/reviews/vehicle/' + vehicleId + '?pageNum=1&pageSize=5'),
      api('/c/reviews/vehicle/' + vehicleId + '/rating'),
    ]);

    if (vRes.code !== 0) { toast(vRes.message || '加载失败', 'error'); return; }
    const v = vRes.data;
    currentVehicle = v;

    document.getElementById('detail-name').textContent = v.brandModel || '';
    document.getElementById('detail-plate').textContent = v.plateNumber || '';
    const price = v.dailyPrice || v.pricePerDay || 0;
    document.getElementById('detail-price').textContent = '¥' + price;
    document.getElementById('detail-price2').textContent = '¥' + price;
    document.getElementById('detail-vin').textContent = v.vin || '';
    document.getElementById('detail-mileage').textContent = (v.mileage || 0) + ' km';

    // 评分
    if (ratingRes.code === 0 && ratingRes.data != null) {
      document.getElementById('detail-rating').textContent = '⭐ ' + Number(ratingRes.data).toFixed(1);
    } else {
      document.getElementById('detail-rating').textContent = '';
    }

    // 评价列表
    const reviews = (reviewRes.code === 0) ? (reviewRes.data.records || reviewRes.data.items || reviewRes.data || []) : [];
    const reviewEl = document.getElementById('detail-reviews');
    if (!reviews.length) {
      reviewEl.innerHTML = '<div style="color:#8c8c8c;font-size:13px;padding:8px 0">暂无评价</div>';
    } else {
      reviewEl.innerHTML = reviews.map(r => `
        <div class="review-item">
          <div class="review-header">
            <span class="review-stars">${'★'.repeat(r.rating || 0)}${'☆'.repeat(5 - (r.rating || 0))}</span>
            <span class="review-date">${fmtDate(r.createdAt)}</span>
          </div>
          <div class="review-content">${r.content || ''}</div>
        </div>
      `).join('');
    }

    // 收藏状态
    if (currentUser) {
      try {
        const favRes = await api('/c/favorites/' + currentUser.userId + '/vehicle/' + vehicleId + '/check');
        const isFav = favRes.code === 0 && favRes.data === true;
        updateFavIcon(isFav);
      } catch (e) { updateFavIcon(false); }
    }
  } catch (e) {
    toast('网络错误', 'error');
  }
}

function updateFavIcon(isFav) {
  const icon = document.getElementById('fav-icon');
  if (!icon) return;
  if (isFav) {
    icon.setAttribute('fill', '#f59e0b');
    icon.setAttribute('stroke', '#f59e0b');
  } else {
    icon.setAttribute('fill', 'none');
    icon.setAttribute('stroke', '#bbb');
  }
  icon.dataset.fav = isFav ? '1' : '0';
}

async function toggleFavorite() {
  if (!currentUser) { toast('请先登录', 'error'); return; }
  if (!currentVehicle) return;
  const isFav = document.getElementById('fav-icon').dataset.fav === '1';
  const url = '/c/favorites/' + currentUser.userId + '/vehicle/' + currentVehicle.vehicleId;
  try {
    const res = await api(url, { method: isFav ? 'DELETE' : 'POST' });
    if (res.code !== 0) { toast(res.message || '操作失败', 'error'); return; }
    updateFavIcon(!isFav);
    toast(isFav ? '已取消收藏' : '已收藏');
  } catch (e) {
    toast('网络错误', 'error');
  }
}

function showBookPage() {
  if (!currentUser) { toast('请先登录', 'error'); return; }
  if (!currentUser.isVerified) {
    toast('请先完成实名认证', 'error');
    _backTarget = 'vehicle-detail';
    showPage('verification');
    return;
  }
  selectedCoupon = null;
  document.getElementById('coupon-hint').textContent = '点击选择 ›';
  document.getElementById('fee-detail').style.display = 'none';
  document.getElementById('book-total-price').textContent = '—';

  // 填充车辆卡片
  const v = currentVehicle;
  document.getElementById('book-vehicle-card').innerHTML = `
    <div style="display:flex;align-items:center;gap:12px;padding:12px 16px">
      <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="#6366f1" stroke-width="1.5">
        <rect x="1" y="3" width="15" height="13" rx="2"/><path d="M16 8h4l3 5v3h-7V8z"/>
        <circle cx="5.5" cy="18.5" r="2.5"/><circle cx="18.5" cy="18.5" r="2.5"/>
      </svg>
      <div>
        <div style="font-weight:600">${v.brandModel || ''}</div>
        <div style="font-size:12px;color:#8c8c8c">${v.plateNumber || ''}</div>
      </div>
      <div style="margin-left:auto;color:#ef4444;font-weight:700">¥${v.dailyPrice || v.pricePerDay || 0}/天</div>
    </div>
  `;

  // 加载门店
  loadBookStores();
  _backTarget = 'vehicle-detail';
  showPage('book');

  // 监听时间变化
  document.getElementById('book-start').oninput = calcFee;
  document.getElementById('book-end').oninput = calcFee;
}

async function loadBookStores() {
  try {
    const res = await api('/stores?pageNum=1&pageSize=100');
    if (res.code !== 0) return;
    const stores = res.data.records || res.data.items || res.data || [];
    ['book-pickup-store', 'book-return-store'].forEach(id => {
      const sel = document.getElementById(id);
      sel.innerHTML = '<option value="">请选择</option>';
      stores.forEach(s => {
        const opt = document.createElement('option');
        opt.value = s.storeId;
        opt.textContent = s.storeName;
        sel.appendChild(opt);
      });
    });
    // 预选首页已选门店
    const homeStore = document.getElementById('home-store-select').value;
    if (homeStore) {
      document.getElementById('book-pickup-store').value = homeStore;
      document.getElementById('book-return-store').value = homeStore;
    }
  } catch (e) { /* ignore */ }
}

function calcFee() {
  const start = document.getElementById('book-start').value;
  const end = document.getElementById('book-end').value;
  if (!start || !end) return;
  const ms = new Date(end) - new Date(start);
  if (ms <= 0) { toast('还车时间须晚于取车时间', 'error'); return; }
  const days = Math.ceil(ms / 86400000);
  const price = currentVehicle ? (currentVehicle.dailyPrice || currentVehicle.pricePerDay || 0) : 0;
  const base = days * price;
  const discount = selectedCoupon ? (selectedCoupon.discountAmount || 0) : 0;
  const afterDiscount = Math.max(0, base - discount);
  const deposit = Math.round(afterDiscount * 0.3 * 100) / 100;
  const total = Math.round((afterDiscount + deposit) * 100) / 100;

  document.getElementById('fee-detail').style.display = '';
  document.getElementById('fee-days-label').textContent = `租金（${days}天）`;
  document.getElementById('fee-base').textContent = '¥' + base.toFixed(2);
  if (discount > 0) {
    document.getElementById('fee-coupon-row').style.display = '';
    document.getElementById('fee-coupon').textContent = '-¥' + discount.toFixed(2);
  } else {
    document.getElementById('fee-coupon-row').style.display = 'none';
  }
  document.getElementById('fee-deposit').textContent = '¥' + deposit.toFixed(2);
  document.getElementById('fee-total').textContent = '¥' + total.toFixed(2);
  document.getElementById('book-total-price').textContent = total.toFixed(2);
}

/* ===== 下单 ===== */
async function submitOrder() {
  if (!currentUser || !currentVehicle) { toast('数据异常', 'error'); return; }
  const startVal = document.getElementById('book-start').value;
  const endVal = document.getElementById('book-end').value;
  const pickupStore = document.getElementById('book-pickup-store').value;
  const returnStore = document.getElementById('book-return-store').value;
  if (!startVal || !endVal) { toast('请选择租期', 'error'); return; }
  if (!pickupStore || !returnStore) { toast('请选择门店', 'error'); return; }
  if (new Date(endVal) <= new Date(startVal)) { toast('还车时间须晚于取车时间', 'error'); return; }

  const body = {
    vehicleId: currentVehicle.vehicleId,
    pickupStoreId: Number(pickupStore),
    returnStoreId: Number(returnStore),
    startDate: toISO(startVal),
    endDate: toISO(endVal),
    couponId: selectedCoupon ? selectedCoupon.couponId : null,
  };

  try {
    const res = await api('/c/orders/' + currentUser.userId, {
      method: 'POST',
      body: JSON.stringify(body),
    });
    if (res.code !== 0) { toast(res.message || '下单失败', 'error'); return; }
    const order = res.data;
    toast('下单成功');
    showPayPage(order.orderId);
  } catch (e) {
    toast('网络错误', 'error');
  }
}

/* ===== 支付 ===== */
async function showPayPage(orderId) {
  _currentPayOrderId = orderId;
  _backTarget = 'orders';
  showPage('pay');
  try {
    const res = await api('/c/orders/' + orderId);
    if (res.code !== 0) { toast(res.message || '加载失败', 'error'); return; }
    const o = res.data;
    currentOrder = o;
    const total = o.totalPrice || o.actualPay || 0;
    const deposit = Math.round(total * 0.3 * 100) / 100;
    document.getElementById('pay-amount').textContent = Number(total).toFixed(2);
    document.getElementById('pay-deposit').textContent = deposit.toFixed(2);
    document.getElementById('pay-btn-amount').textContent = Number(total).toFixed(2);
    document.getElementById('pay-sn').textContent = o.orderSn || o.orderId || '';
    // 计算天数
    if (o.startDate && o.endDate) {
      const days = Math.ceil((new Date(o.endDate) - new Date(o.startDate)) / 86400000);
      document.getElementById('pay-days').textContent = days + ' 天';
    }
    document.getElementById('pay-start').textContent = fmtDate(o.startDate);
    document.getElementById('pay-end').textContent = fmtDate(o.endDate);
  } catch (e) {
    toast('网络错误', 'error');
  }
}

function selectPayMethod(el) {
  document.querySelectorAll('.pay-method').forEach(m => {
    m.classList.remove('active');
    const checkId = 'check-' + m.dataset.method;
    const checkEl = document.getElementById(checkId);
    if (checkEl) checkEl.textContent = '';
  });
  el.classList.add('active');
  const checkEl = document.getElementById('check-' + el.dataset.method);
  if (checkEl) checkEl.textContent = '✓';
}

async function doPay() {
  if (!_currentPayOrderId) { toast('订单异常', 'error'); return; }
  const activeMethod = document.querySelector('.pay-method.active');
  const method = activeMethod ? activeMethod.dataset.method : 'ALIPAY';
  try {
    const res = await api('/c/orders/' + _currentPayOrderId + '/pay?paymentMethod=' + method, {
      method: 'PUT',
    });
    if (res.code !== 0) { toast(res.message || '支付失败', 'error'); return; }
    toast('支付成功');
    showOrderDetail(_currentPayOrderId);
  } catch (e) {
    toast('网络错误', 'error');
  }
}

/* ===== 订单列表 ===== */
const ORDER_STATUS_MAP = {
  0: { label: '待支付', color: '#f59e0b' },
  1: { label: '待取车', color: '#3b82f6' },
  2: { label: '租赁中', color: '#10b981' },
  3: { label: '待评价', color: '#8b5cf6' },
  4: { label: '已完成', color: '#6b7280' },
  5: { label: '已取消', color: '#ef4444' },
  6: { label: '已退款', color: '#6b7280' },
};

async function loadOrders(status) {
  if (!currentUser) return;
  const listEl = document.getElementById('order-list');
  listEl.innerHTML = '<div style="text-align:center;padding:32px;color:#8c8c8c">加载中…</div>';
  let url = '/c/orders/user/' + currentUser.userId + '?pageNum=1&pageSize=50';
  if (status !== '' && status != null) url += '&status=' + status;
  try {
    const res = await api(url);
    if (res.code !== 0) { toast(res.message || '加载失败', 'error'); listEl.innerHTML = ''; return; }
    const orders = res.data.items || res.data.records || res.data || [];
    if (!orders.length) {
      listEl.innerHTML = '<div style="text-align:center;padding:48px;color:#8c8c8c">暂无订单</div>';
      return;
    }
    listEl.innerHTML = orders.map(o => {
      const st = ORDER_STATUS_MAP[o.status] || { label: '未知', color: '#8c8c8c' };
      return `
        <div class="order-card" onclick="showOrderDetail(${o.orderId})">
          <div class="order-card-header">
            <span class="order-sn">${o.orderSn || ('订单#' + o.orderId)}</span>
            <span class="order-status-tag" style="color:${st.color}">${st.label}</span>
          </div>
          <div class="order-card-body">
            <div class="order-info-row"><span>车辆</span><span>${o.brandModel || o.vehicleId || ''} ${o.plateNumber ? '(' + o.plateNumber + ')' : ''}</span></div>
            <div class="order-info-row"><span>取车</span><span>${fmtDate(o.startDate)}</span></div>
            <div class="order-info-row"><span>还车</span><span>${fmtDate(o.endDate)}</span></div>
          </div>
          <div class="order-card-footer">
            <span>合计</span>
            <span class="order-price">¥${Number(o.totalPrice || o.actualPay || 0).toFixed(2)}</span>
          </div>
        </div>
      `;
    }).join('');
  } catch (e) {
    toast('网络错误', 'error');
    listEl.innerHTML = '';
  }
}

function switchOrderTab(el) {
  document.querySelectorAll('#order-tabs .order-tab').forEach(t => t.classList.remove('active'));
  el.classList.add('active');
  loadOrders(el.dataset.status);
}

function showOrdersWithStatus(status) {
  _backTarget = 'mine';
  showPage('orders');
  // 激活对应tab
  const tab = document.querySelector('#order-tabs .order-tab[data-status="' + status + '"]');
  if (tab) {
    document.querySelectorAll('#order-tabs .order-tab').forEach(t => t.classList.remove('active'));
    tab.classList.add('active');
  }
  loadOrders(status);
}

/* ===== 订单详情 ===== */
async function showOrderDetail(orderId) {
  _backTarget = 'orders';
  showPage('order-detail');
  try {
    const res = await api('/c/orders/' + orderId);
    if (res.code !== 0) { toast(res.message || '加载失败', 'error'); return; }
    const o = res.data;
    currentOrder = o;
    const st = ORDER_STATUS_MAP[o.status] || { label: '未知', color: '#8c8c8c' };

    document.getElementById('order-status-banner').innerHTML = `
      <div style="font-size:22px;font-weight:700;color:${st.color}">${st.label}</div>
      <div style="font-size:13px;color:#8c8c8c;margin-top:4px">${o.orderSn || ('订单#' + o.orderId)}</div>
    `;

    document.getElementById('order-detail-info').innerHTML = `
      <div class="info-row"><span>车辆</span><span>${o.brandModel || ''} ${o.plateNumber ? '(' + o.plateNumber + ')' : ''}</span></div>
      <div class="info-row"><span>取车门店</span><span>${o.pickupStoreName || o.pickupStoreId || ''}</span></div>
      <div class="info-row"><span>还车门店</span><span>${o.returnStoreName || o.returnStoreId || ''}</span></div>
      <div class="info-row"><span>取车时间</span><span>${fmtDate(o.startDate)}</span></div>
      <div class="info-row"><span>还车时间</span><span>${fmtDate(o.endDate)}</span></div>
      <div class="info-row"><span>订单金额</span><span style="color:#ef4444;font-weight:600">¥${Number(o.totalPrice || 0).toFixed(2)}</span></div>
      ${o.actualPay != null ? `<div class="info-row"><span>实付金额</span><span style="color:#ef4444;font-weight:600">¥${Number(o.actualPay).toFixed(2)}</span></div>` : ''}
      ${o.cancelReason ? `<div class="info-row"><span>取消原因</span><span>${o.cancelReason}</span></div>` : ''}
    `;

    // 操作按钮
    const actionsEl = document.getElementById('order-detail-actions');
    let btns = '';
    if (o.status === 0) {
      btns = `
        <button class="btn-main" onclick="showPayPage(${o.orderId})">去支付</button>
        <button class="btn-main btn-outline" style="margin-top:10px" onclick="cancelOrder(${o.orderId})">取消订单</button>
      `;
    } else if (o.status === 3) {
      btns = `<button class="btn-main" onclick="showReviewPage(${o.orderId})">去评价</button>`;
    }
    // 同步状态按钮（通用）
    if (o.status >= 1 && o.status <= 3) {
      btns += `<button class="btn-main btn-outline" style="margin-top:10px" onclick="syncOrderStatus(${o.orderId})">刷新状态</button>`;
    }
    actionsEl.innerHTML = btns;
  } catch (e) {
    toast('网络错误', 'error');
  }
}

async function cancelOrder(orderId) {
  const reason = prompt('请输入取消原因（可选）') ?? '';
  try {
    const res = await api('/c/orders/' + orderId + '/cancel?reason=' + encodeURIComponent(reason), {
      method: 'PUT',
    });
    if (res.code !== 0) { toast(res.message || '取消失败', 'error'); return; }
    toast('订单已取消');
    showOrderDetail(orderId);
  } catch (e) {
    toast('网络错误', 'error');
  }
}

async function syncOrderStatus(orderId) {
  try {
    const res = await api('/c/orders/' + orderId + '/sync', { method: 'PUT' });
    if (res.code !== 0) { toast(res.message || '同步失败', 'error'); return; }
    toast('状态已更新');
    showOrderDetail(orderId);
  } catch (e) {
    toast('网络错误', 'error');
  }
}

/* ===== 评价 ===== */
const RATING_LABELS = ['', '很差', '较差', '一般', '不错', '非常好'];

function showReviewPage(orderId) {
  _reviewOrderId = orderId;
  _currentRating = 5;
  _backTarget = 'order-detail';
  setRating(5);
  document.getElementById('review-content').value = '';
  showPage('review');
}

function setRating(n) {
  _currentRating = n;
  document.querySelectorAll('#stars-row .star').forEach(s => {
    s.classList.toggle('active', Number(s.dataset.v) <= n);
  });
  document.getElementById('rating-label').textContent = RATING_LABELS[n] || '';
}

async function submitReview() {
  if (!currentUser || !_reviewOrderId) { toast('数据异常', 'error'); return; }
  const content = document.getElementById('review-content').value.trim();
  if (!content) { toast('请填写评价内容', 'error'); return; }
  try {
    const res = await api('/c/reviews/' + currentUser.userId, {
      method: 'POST',
      body: JSON.stringify({
        orderId: _reviewOrderId,
        rating: _currentRating,
        content,
      }),
    });
    if (res.code !== 0) { toast(res.message || '提交失败', 'error'); return; }
    toast('评价成功');
    _backTarget = 'orders';
    showPage('orders');
    loadOrders('');
  } catch (e) {
    toast('网络错误', 'error');
  }
}

/* ===== 实名认证 ===== */
async function loadVerification() {
  if (!currentUser) return;
  const statusCard = document.getElementById('verify-status-card');
  const formWrap = document.getElementById('verify-form-wrap');
  statusCard.innerHTML = '<div style="text-align:center;padding:24px;color:#8c8c8c">加载中…</div>';
  formWrap.style.display = 'none';
  try {
    const res = await api('/c/verification/' + currentUser.userId);
    if (res.code !== 0 && res.code !== 404) {
      statusCard.innerHTML = '';
      formWrap.style.display = '';
      return;
    }
    const v = res.data;
    if (!v) {
      // 未提交
      statusCard.innerHTML = `
        <div class="card" style="margin-top:12px;text-align:center;padding:24px">
          <div style="font-size:32px;margin-bottom:8px">📋</div>
          <div style="font-weight:600;margin-bottom:4px">尚未提交认证</div>
          <div style="font-size:13px;color:#8c8c8c">请填写下方信息完成实名认证</div>
        </div>
      `;
      formWrap.style.display = '';
    } else if (v.status === 0) {
      statusCard.innerHTML = `
        <div class="card" style="margin-top:12px;text-align:center;padding:24px">
          <div style="font-size:32px;margin-bottom:8px">⏳</div>
          <div style="font-weight:600;color:#f59e0b;margin-bottom:4px">审核中</div>
          <div style="font-size:13px;color:#8c8c8c">您的认证信息正在审核，请耐心等待</div>
        </div>
      `;
    } else if (v.status === 1) {
      statusCard.innerHTML = `
        <div class="card" style="margin-top:12px;text-align:center;padding:24px">
          <div style="font-size:32px;margin-bottom:8px">✅</div>
          <div style="font-weight:600;color:#10b981;margin-bottom:4px">认证已通过</div>
          <div style="font-size:13px;color:#8c8c8c">${v.realName || ''} · ${v.idCard || ''}</div>
        </div>
      `;
      // 更新本地用户认证状态
      currentUser.isVerified = true;
      localStorage.setItem('c_user', JSON.stringify(currentUser));
    } else if (v.status === 2) {
      statusCard.innerHTML = `
        <div class="card" style="margin-top:12px;text-align:center;padding:24px">
          <div style="font-size:32px;margin-bottom:8px">❌</div>
          <div style="font-weight:600;color:#ef4444;margin-bottom:4px">认证被拒绝</div>
          <div style="font-size:13px;color:#8c8c8c">${v.rejectReason || '请重新提交认证'}</div>
        </div>
      `;
      formWrap.style.display = '';
    }
  } catch (e) {
    statusCard.innerHTML = '';
    formWrap.style.display = '';
  }
}

async function submitVerification() {
  if (!currentUser) return;
  const realName = document.getElementById('v-realname').value.trim();
  const idCard = document.getElementById('v-idcard').value.trim();
  const driverLicense = document.getElementById('v-license').value.trim();
  if (!realName || !idCard || !driverLicense) { toast('请填写完整信息', 'error'); return; }
  if (idCard.length !== 18) { toast('身份证号应为18位', 'error'); return; }
  try {
    const res = await api('/c/verification/' + currentUser.userId, {
      method: 'POST',
      body: JSON.stringify({ realName, idCard, driverLicense }),
    });
    if (res.code !== 0) { toast(res.message || '提交失败', 'error'); return; }
    toast('提交成功，等待审核');
    loadVerification();
  } catch (e) {
    toast('网络错误', 'error');
  }
}

/* ===== 优惠券 ===== */
async function switchCouponTab(el) {
  if (!el) return;
  document.querySelectorAll('.coupon-tab').forEach(t => t.classList.remove('active'));
  el.classList.add('active');
  if (el.dataset.type === 'mine') {
    loadMyCoupons();
  } else {
    loadAvailableCoupons();
  }
}

async function loadMyCoupons() {
  if (!currentUser) return;
  const listEl = document.getElementById('coupon-list');
  listEl.innerHTML = '<div style="text-align:center;padding:32px;color:#8c8c8c">加载中…</div>';
  try {
    const res = await api('/c/coupons/' + currentUser.userId);
    if (res.code !== 0) { toast(res.message || '加载失败', 'error'); listEl.innerHTML = ''; return; }
    const coupons = res.data.records || res.data.items || res.data || [];
    if (!coupons.length) {
      listEl.innerHTML = '<div style="text-align:center;padding:48px;color:#8c8c8c">暂无优惠券</div>';
      return;
    }
    listEl.innerHTML = coupons.map(c => renderCouponCard(c, true)).join('');
  } catch (e) {
    toast('网络错误', 'error');
    listEl.innerHTML = '';
  }
}

async function loadAvailableCoupons() {
  const listEl = document.getElementById('coupon-list');
  listEl.innerHTML = '<div style="text-align:center;padding:32px;color:#8c8c8c">加载中…</div>';
  try {
    const res = await api('/c/coupons/available');
    if (res.code !== 0) { toast(res.message || '加载失败', 'error'); listEl.innerHTML = ''; return; }
    const coupons = res.data.records || res.data.items || res.data || [];
    if (!coupons.length) {
      listEl.innerHTML = '<div style="text-align:center;padding:48px;color:#8c8c8c">暂无可领优惠券</div>';
      return;
    }
    listEl.innerHTML = coupons.map(c => renderCouponCard(c, false)).join('');
  } catch (e) {
    toast('网络错误', 'error');
    listEl.innerHTML = '';
  }
}

function renderCouponCard(c, isMine) {
  const isUsed = c.isUsed || c.used;
  const isExpired = c.expireTime && new Date(c.expireTime) < new Date();
  const disabled = isMine && (isUsed || isExpired);
  return `
    <div class="coupon-card ${disabled ? 'coupon-disabled' : ''}">
      <div class="coupon-left">
        <div class="coupon-amount">¥${c.discountAmount || c.amount || 0}</div>
        <div class="coupon-min">满${c.minAmount || c.minOrderAmount || 0}元可用</div>
      </div>
      <div class="coupon-right">
        <div class="coupon-name">${c.couponName || c.name || '优惠券'}</div>
        <div class="coupon-expire">${c.expireTime ? '有效期至 ' + fmtDate(c.expireTime).slice(0, 10) : '长期有效'}</div>
        ${isMine
          ? `<div class="coupon-action">
              ${isUsed ? '<span style="color:#8c8c8c">已使用</span>'
                : isExpired ? '<span style="color:#8c8c8c">已过期</span>'
                : `<button class="coupon-select-btn" onclick="selectCouponForOrder(${JSON.stringify(c).replace(/"/g, '&quot;')})">使用</button>`}
            </div>`
          : `<button class="coupon-receive-btn" onclick="receiveCoupon(${c.couponId})">领取</button>`
        }
      </div>
    </div>
  `;
}

function selectCouponForOrder(c) {
  selectedCoupon = c;
  document.getElementById('coupon-hint').textContent = '-¥' + (c.discountAmount || c.amount || 0);
  toast('已选择优惠券');
  _backTarget = 'book';
  showPage('book');
  calcFee();
}

async function receiveCoupon(couponId) {
  if (!currentUser) { toast('请先登录', 'error'); return; }
  try {
    const res = await api('/c/coupons/' + currentUser.userId + '/receive/' + couponId, { method: 'POST' });
    if (res.code !== 0) { toast(res.message || '领取失败', 'error'); return; }
    toast('领取成功');
    loadAvailableCoupons();
  } catch (e) {
    toast('网络错误', 'error');
  }
}

/* ===== 收藏 ===== */
async function loadFavorites() {
  if (!currentUser) return;
  const listEl = document.getElementById('fav-list');
  listEl.innerHTML = '<div style="text-align:center;padding:32px;color:#8c8c8c">加载中…</div>';
  try {
    const res = await api('/c/favorites/' + currentUser.userId);
    if (res.code !== 0) { toast(res.message || '加载失败', 'error'); listEl.innerHTML = ''; return; }
    const favs = res.data.records || res.data.items || res.data || [];
    if (!favs.length) {
      listEl.innerHTML = '<div style="text-align:center;padding:48px;color:#8c8c8c">暂无收藏</div>';
      return;
    }
    listEl.innerHTML = favs.map(f => `
      <div class="vehicle-card" onclick="showVehicleDetail(${f.vehicleId})">
        <div class="vc-icon">
          <svg width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="#f59e0b" stroke-width="1.5">
            <rect x="1" y="3" width="15" height="13" rx="2"/><path d="M16 8h4l3 5v3h-7V8z"/>
            <circle cx="5.5" cy="18.5" r="2.5"/><circle cx="18.5" cy="18.5" r="2.5"/>
          </svg>
        </div>
        <div class="vc-info">
          <div class="vc-name">${f.brandModel || ''}</div>
          <div class="vc-plate">${f.plateNumber || ''}</div>
          <div class="vc-price">¥${f.dailyPrice || f.pricePerDay || 0}<span style="font-size:12px;color:#8c8c8c">/天</span></div>
        </div>
        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="#bbb" stroke-width="2"><polyline points="9 18 15 12 9 6"/></svg>
      </div>
    `).join('');
  } catch (e) {
    toast('网络错误', 'error');
    listEl.innerHTML = '';
  }
}

/* ===== 个人中心 ===== */
function loadMine() {
  if (!currentUser) return;
  document.getElementById('mine-name').textContent = currentUser.nickname || currentUser.phone || '';
  document.getElementById('mine-phone').textContent = currentUser.phone || '';

  const verifyCard = document.getElementById('mine-verify-card');
  if (currentUser.isVerified) {
    verifyCard.innerHTML = `
      <div style="display:flex;align-items:center;gap:8px;padding:12px 16px;background:#f0fdf4;border-radius:10px;margin:0 16px 12px;color:#10b981">
        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#10b981" stroke-width="2"><polyline points="20 6 9 17 4 12"/></svg>
        <span style="font-size:14px;font-weight:500">实名认证已通过</span>
      </div>
    `;
  } else {
    verifyCard.innerHTML = `
      <div style="display:flex;align-items:center;gap:8px;padding:12px 16px;background:#fffbeb;border-radius:10px;margin:0 16px 12px;color:#f59e0b;cursor:pointer">
        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#f59e0b" stroke-width="2"><circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/></svg>
        <span style="font-size:14px;font-weight:500">未完成实名认证，点击前往 →</span>
      </div>
    `;
  }
}

/* ===== 修改资料 ===== */
function loadProfile() {
  if (!currentUser) return;
  document.getElementById('profile-nickname').value = currentUser.nickname || '';
  document.getElementById('profile-old-pwd').value = '';
  document.getElementById('profile-new-pwd').value = '';
}

async function saveProfile() {
  if (!currentUser) return;
  const nickname = document.getElementById('profile-nickname').value.trim();
  if (!nickname) { toast('请输入昵称', 'error'); return; }
  try {
    const res = await api('/c/users/' + currentUser.userId + '?nickname=' + encodeURIComponent(nickname), {
      method: 'PUT',
    });
    if (res.code !== 0) { toast(res.message || '保存失败', 'error'); return; }
    currentUser.nickname = nickname;
    localStorage.setItem('c_user', JSON.stringify(currentUser));
    toast('保存成功');
    document.getElementById('mine-name').textContent = nickname;
  } catch (e) {
    toast('网络错误', 'error');
  }
}

async function changePwd() {
  if (!currentUser) return;
  const oldPassword = document.getElementById('profile-old-pwd').value;
  const newPassword = document.getElementById('profile-new-pwd').value;
  if (!oldPassword || !newPassword) { toast('请填写原密码和新密码', 'error'); return; }
  if (newPassword.length < 6) { toast('新密码至少6位', 'error'); return; }
  try {
    const res = await api('/c/users/' + currentUser.userId + '/password?oldPassword=' + encodeURIComponent(oldPassword) + '&newPassword=' + encodeURIComponent(newPassword), {
      method: 'PUT',
    });
    if (res.code !== 0) { toast(res.message || '修改失败', 'error'); return; }
    toast('密码修改成功，请重新登录');
    setTimeout(doLogout, 1500);
  } catch (e) {
    toast('网络错误', 'error');
  }
}

/* ===== 初始化 ===== */
document.addEventListener('DOMContentLoaded', () => {
  if (currentUser) {
    document.getElementById('page-login').style.display = 'none';
    document.getElementById('app').style.display = '';
    initApp();
  } else {
    document.getElementById('page-login').classList.add('active');
    document.getElementById('app').style.display = 'none';
  }
});

