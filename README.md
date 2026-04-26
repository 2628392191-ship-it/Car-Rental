# 租车系统 CarRentalSystem

基于 ASP.NET Core 8.0 + MySQL 构建的租车管理平台，提供管理端（B端）和用户端（C端）两套完整的业务流程。

---

## 技术栈

| 层次 | 技术 |
|------|------|
| 后端框架 | ASP.NET Core 8.0 Web API |
| ORM | Entity Framework Core 8.0 |
| 数据库 | MySQL 8.4 |
| 数据库驱动 | Pomelo.EntityFrameworkCore.MySql 8.0 |
| API 文档 | Swagger / Swashbuckle |
| 前端（管理端） | 原生 HTML + CSS + JavaScript |
| 前端（用户端） | 原生 HTML + CSS + JavaScript（移动端适配） |

---

## 项目结构

```
CarRentalSystem/
├── CarRentalSystem.sln
├── CarRentalSystem.API/            # Web API 层（入口）
│   ├── Controllers/                # 控制器（12个）
│   ├── wwwroot/                    # 静态前端文件
│   │   ├── index.html              # 管理端页面
│   │   ├── style.css               # 管理端样式
│   │   ├── app.js                  # 管理端逻辑
│   │   ├── c-user.html             # 用户端页面
│   │   ├── c-user.css              # 用户端样式
│   │   └── c-user.js               # 用户端逻辑
│   ├── appsettings.json
│   └── Program.cs
├── CarRentalSystem.Core/           # 核心领域层
│   ├── Entities/                   # 实体类（9个）
│   ├── DTOs/                       # 数据传输对象
│   ├── Common/                     # 通用响应封装
│   ├── Constants/                  # 状态常量
│   └── Exceptions/                 # 业务异常
├── CarRentalSystem.Infrastructure/ # 基础设施层
│   └── Data/CarRentalDbContext.cs  # EF Core 数据库上下文
└── Database/
    └── car_rental_system.sql       # 数据库初始化脚本
```

---

## 快速启动

### 环境要求

- .NET 8.0 SDK
- MySQL 8.x

### 步骤

**1. 初始化数据库**

```sql
-- 在 MySQL 中执行
source Database/car_rental_system.sql
```

**2. 修改数据库连接字符串**

编辑 `CarRentalSystem.API/appsettings.json`：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1;Port=3306;Database=car_rental_system;User=root;Password=你的密码;TreatTinyAsBoolean=false;"
  }
}
```

**3. 启动项目**

```bash
cd CarRentalSystem.API
dotnet run
```

启动后访问：
- 管理端：`http://localhost:5000`
- 用户端：`http://localhost:5000/c-user.html`
- API 文档：`http://localhost:5000/swagger`

### 默认账号

| 角色 | 账号 | 密码 |
|------|------|------|
| 超级管理员 | admin | （见数据库） |
| 北京朝阳店长 | manager_bj | （见数据库） |
| 用户端测试 | 13900000001 | 123456 |

---

## 数据库设计

共 13 张表，分为 B 端业务表（`bus_` 前缀）、C 端业务表（`c_` 前缀）和系统表（`sys_` 前缀）。

```
sys_admin           员工/管理员
bus_store           门店
bus_vehicle         车辆资产
bus_customer        客户档案
bus_order           B端订单
bus_maintenance     车辆维保记录
c_user              C端用户
c_order             C端订单
c_coupon            优惠券
c_user_coupon       用户领券记录
c_order_review      订单评价
c_user_favorite     用户收藏
c_user_verification 实名认证记录
```

---

## 功能模块

### 管理端（B端）

#### 控制台
- 营业门店数、空闲车辆数、进行中订单数、客户总数统计
- 进行中订单实时列表

#### 门店管理 `GET/POST/PUT /api/stores`
- 门店的增删改查、分页筛选
- 一键切换营业/停业状态

#### 车辆管理 `GET/POST/PUT /api/vehicles`
- 车辆档案的增删改查（车牌号、车架号、品牌型号、日租价）
- 状态联动操作：

| 车辆状态 | 可用操作 |
|----------|----------|
| 空闲 | 编辑 / 调度（跨门店） / 送维保 / 报废 |
| 租赁中 | 无操作（等待还车） |
| 维保中 | 出厂恢复 |
| 已报废 | 无操作 |

#### 客户管理 `GET/POST/PUT /api/customers`
- 客户档案管理（姓名、手机号、身份证、驾驶证）
- 黑名单管理：加入/移出黑名单，黑名单客户无法下单

#### 订单管理 `GET/POST/PUT /api/orders`
- 创建订单、分页查询、状态筛选
- 状态联动操作：

| 订单状态 | 可用操作 |
|----------|----------|
| 待取车 | 确认取车 / 取消订单 |
| 租赁中 | 办理还车（支持超时费、异地还车费、额外费用） |
| 已完成 | 无操作 |
| 已取消 | 无操作 |

- 还车时自动计算：超时费（¥50/小时）、异地调度费（¥200）、额外损耗费

#### 维保管理 `GET/POST/PUT /api/maintenances`
- 新建维保记录（日常保养 / 故障维修 / 事故维修）
- 完成维保并自动恢复车辆为空闲状态
- 查询维保历史、统计单车总维保费用

#### 员工管理 `GET/POST/PUT /api/admins`
- 员工账号管理，支持三种角色：超管（ADMIN）/ 店长（MANAGER）/ 店员（STAFF）
- 在职/离职状态切换

---

### 用户端（C端）

#### 用户注册/登录 `POST /api/c/users`
- 手机号 + 密码注册登录

#### 车辆浏览
- 首页展示全部可租车辆列表（品牌、日租价、评分）
- 车辆详情页（车况、里程、评价列表、平均评分）

#### 下单流程 `POST /api/c/orders`
- 选择取还车门店、起止日期，自动计算租金
- 支持使用优惠券（满减券 / 折扣券 / 新人券）
- 模拟支付（支付宝 / 微信 / 银行卡）

#### 我的订单 `GET /api/c/orders/user/{userId}`
- 订单状态：待支付 → 已支付待取车 → 租赁中 → 待评价 → 已完成
- 支持取消订单、申请退款

#### 实名认证 `POST /api/c/verifications`
- 提交真实姓名、身份证号、驾驶证档案号
- 认证通过后自动关联 B 端客户档案，解锁下单权限

#### 我的收藏 `GET/POST/DELETE /api/c/favorites`
- 收藏/取消收藏车辆，收藏列表展示车辆信息及日租价

#### 优惠券 `GET /api/c/coupons`
- 领取优惠券，查看我的券包（未使用 / 已使用 / 已过期）

#### 评价 `POST /api/c/reviews`
- 订单完成后对车辆进行 1-5 星评价，支持文字内容

---

## API 接口总览

| 前缀 | 说明 |
|------|------|
| `/api/stores` | 门店管理 |
| `/api/vehicles` | 车辆管理 |
| `/api/customers` | 客户档案 |
| `/api/orders` | B端订单 |
| `/api/maintenances` | 维保记录 |
| `/api/admins` | 员工管理 |
| `/api/c/users` | C端用户 |
| `/api/c/orders` | C端订单 |
| `/api/c/coupons` | 优惠券 |
| `/api/c/favorites` | 用户收藏 |
| `/api/c/reviews` | 订单评价 |
| `/api/c/verifications` | 实名认证 |

所有接口统一返回格式：

```json
{
  "code": 0,
  "message": "success",
  "data": { ... }
}
```

分页接口返回：

```json
{
  "code": 0,
  "data": {
    "total": 100,
    "current": 1,
    "size": 10,
    "records": [ ... ]
  }
}
```

---

## 状态码说明

### 车辆状态
| 值 | 含义 |
|----|------|
| 0 | 空闲 |
| 1 | 租赁中 |
| 2 | 维保中 |
| 3 | 已报废 |

### B端订单状态
| 值 | 含义 |
|----|------|
| 0 | 待取车 |
| 1 | 租赁中 |
| 2 | 已完成 |
| 3 | 已取消 |

### C端订单状态
| 值 | 含义 |
|----|------|
| 0 | 待支付 |
| 1 | 已支付待取车 |
| 2 | 租赁中 |
| 3 | 待评价 |
| 4 | 已完成 |
| 5 | 已取消 |
| 6 | 已退款 |

### 客户状态
| 值 | 含义 |
|----|------|
| 1 | 正常 |
| 2 | 黑名单 |

### 实名认证状态
| 值 | 含义 |
|----|------|
| 0 | 待审核 |
| 1 | 已通过 |
| 2 | 已拒绝 |
