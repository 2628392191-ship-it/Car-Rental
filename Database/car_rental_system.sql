/*
 Navicat Premium Dump SQL

 Source Server         : mysql84
 Source Server Type    : MySQL
 Source Server Version : 80400 (8.4.0)
 Source Host           : localhost:3306
 Source Schema         : car_rental_system

 Target Server Type    : MySQL
 Target Server Version : 80400 (8.4.0)
 File Encoding         : 65001

 Date: 26/04/2026 17:40:41
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for bus_customer
-- ----------------------------
DROP TABLE IF EXISTS `bus_customer`;
CREATE TABLE `bus_customer`  (
  `customer_id` bigint NOT NULL AUTO_INCREMENT COMMENT '客户唯一ID',
  `name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '客户真实姓名',
  `phone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '手机号',
  `id_card` varchar(18) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '身份证号（实名制风控）',
  `driver_license` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '驾驶证档案号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '状态: 1-正常, 2-黑名单（禁止租车）',
  PRIMARY KEY (`customer_id`) USING BTREE,
  UNIQUE INDEX `uk_customer_phone`(`phone` ASC) USING BTREE,
  INDEX `idx_customer_id_card`(`id_card` ASC) USING BTREE,
  INDEX `idx_customer_status`(`status` ASC) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 6 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '客户档案表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of bus_customer
-- ----------------------------
INSERT INTO `bus_customer` VALUES (1, '小明', '13900000001', '110101199001011234', 'D110101199001011234', 2);
INSERT INTO `bus_customer` VALUES (2, '小红', '13900000002', '110101199002022345', 'D110101199002022345', 1);
INSERT INTO `bus_customer` VALUES (3, '小刚', '13900000003', '110101199003033456', 'D110101199003033456', 1);
INSERT INTO `bus_customer` VALUES (4, '小李', '13900000004', '310101199004044567', 'D310101199004044567', 1);
INSERT INTO `bus_customer` VALUES (5, '小美', '13900000005', '440101199005055678', 'D440101199005055678', 2);

-- ----------------------------
-- Table structure for bus_maintenance
-- ----------------------------
DROP TABLE IF EXISTS `bus_maintenance`;
CREATE TABLE `bus_maintenance`  (
  `record_id` bigint NOT NULL AUTO_INCREMENT COMMENT '记录ID',
  `vehicle_id` bigint NOT NULL COMMENT '关联维修的车辆ID',
  `type` tinyint(1) NOT NULL COMMENT '维保类型: 1-日常保养, 2-故障维修, 3-事故维修',
  `start_date` datetime NOT NULL COMMENT '进厂/维保开始时间',
  `end_date` datetime NULL DEFAULT NULL COMMENT '出厂/维保结束时间',
  `cost` decimal(10, 2) NULL DEFAULT 0.00 COMMENT '本次维保费用',
  `handler_admin_id` bigint NOT NULL COMMENT '经办/录入员工ID',
  PRIMARY KEY (`record_id`) USING BTREE,
  INDEX `idx_maintenance_vehicle_id`(`vehicle_id` ASC) USING BTREE,
  INDEX `idx_maintenance_handler`(`handler_admin_id` ASC) USING BTREE,
  INDEX `idx_maintenance_start_date`(`start_date` ASC) USING BTREE,
  CONSTRAINT `fk_maintenance_handler` FOREIGN KEY (`handler_admin_id`) REFERENCES `sys_admin` (`admin_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_maintenance_vehicle_id` FOREIGN KEY (`vehicle_id`) REFERENCES `bus_vehicle` (`vehicle_id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 5 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '车辆维保记录表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of bus_maintenance
-- ----------------------------
INSERT INTO `bus_maintenance` VALUES (1, 5, 1, '2024-01-10 09:00:00', '2024-01-10 17:00:00', 800.00, 4);
INSERT INTO `bus_maintenance` VALUES (2, 5, 2, '2024-02-15 10:00:00', '2026-04-17 17:00:00', 0.00, 5);
INSERT INTO `bus_maintenance` VALUES (3, 3, 1, '2024-01-20 08:30:00', '2024-01-20 16:30:00', 600.00, 2);
INSERT INTO `bus_maintenance` VALUES (4, 1, 1, '2023-12-05 09:00:00', '2023-12-05 18:00:00', 500.00, 3);

-- ----------------------------
-- Table structure for bus_order
-- ----------------------------
DROP TABLE IF EXISTS `bus_order`;
CREATE TABLE `bus_order`  (
  `order_id` bigint NOT NULL AUTO_INCREMENT COMMENT '订单内部ID',
  `order_sn` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '业务流水的订单编号',
  `customer_id` bigint NOT NULL COMMENT '关联客户ID',
  `vehicle_id` bigint NOT NULL COMMENT '关联车辆ID',
  `pickup_store_id` bigint NOT NULL COMMENT '预定取车门店',
  `return_store_id` bigint NOT NULL COMMENT '预定还车门店',
  `real_return_store_id` bigint NULL DEFAULT NULL COMMENT '实际还车门店（用于核实是否产生异地调度费）',
  `start_date` datetime NOT NULL COMMENT '起租时间',
  `end_date` datetime NOT NULL COMMENT '预计结束时间',
  `real_return_date` datetime NULL DEFAULT NULL COMMENT '实际还车时间（用于计算超时滞纳金）',
  `total_price` decimal(10, 2) NOT NULL COMMENT '预定时的估算总价',
  `actual_pay` decimal(10, 2) NULL DEFAULT NULL COMMENT '最终实际支付金额（含超时费、车损赔偿等）',
  `status` tinyint(1) NOT NULL DEFAULT 0 COMMENT '0-待取车, 1-租赁中, 2-已完成(已验车结算), 3-已取消',
  `remark` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '后台操作备注（例：右前保险杠有新增刮擦，已扣款）',
  PRIMARY KEY (`order_id`) USING BTREE,
  UNIQUE INDEX `uk_order_sn`(`order_sn` ASC) USING BTREE,
  INDEX `idx_order_customer_id`(`customer_id` ASC) USING BTREE,
  INDEX `idx_order_vehicle_id`(`vehicle_id` ASC) USING BTREE,
  INDEX `idx_order_pickup_store`(`pickup_store_id` ASC) USING BTREE,
  INDEX `idx_order_return_store`(`return_store_id` ASC) USING BTREE,
  INDEX `idx_order_status`(`status` ASC) USING BTREE,
  INDEX `idx_order_start_date`(`start_date` ASC) USING BTREE,
  INDEX `fk_order_real_return_store`(`real_return_store_id` ASC) USING BTREE,
  CONSTRAINT `fk_order_customer_id` FOREIGN KEY (`customer_id`) REFERENCES `bus_customer` (`customer_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_order_pickup_store` FOREIGN KEY (`pickup_store_id`) REFERENCES `bus_store` (`store_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_order_real_return_store` FOREIGN KEY (`real_return_store_id`) REFERENCES `bus_store` (`store_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_order_return_store` FOREIGN KEY (`return_store_id`) REFERENCES `bus_store` (`store_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_order_vehicle_id` FOREIGN KEY (`vehicle_id`) REFERENCES `bus_vehicle` (`vehicle_id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 7 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '订单管理表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of bus_order
-- ----------------------------
INSERT INTO `bus_order` VALUES (1, 'ORD202401150001', 1, 3, 2, 2, 2, '2024-01-15 10:00:00', '2024-01-18 10:00:00', '2024-01-18 09:30:00', 960.00, 960.00, 2, '正常还车，车况良好');
INSERT INTO `bus_order` VALUES (2, 'ORD202402010001', 2, 1, 1, 1, NULL, '2024-02-01 14:00:00', '2024-02-05 14:00:00', NULL, 1200.00, NULL, 2, NULL);
INSERT INTO `bus_order` VALUES (3, 'ORD202402100001', 4, 4, 3, 3, 3, '2024-02-10 09:00:00', '2024-02-12 09:00:00', '2024-02-12 15:00:00', 1600.00, 1800.00, 2, '超时6小时，加收200元');
INSERT INTO `bus_order` VALUES (4, 'ORD202402150001', 5, 6, 4, 4, NULL, '2024-02-15 11:00:00', '2024-02-20 11:00:00', NULL, 3750.00, NULL, 1, NULL);
INSERT INTO `bus_order` VALUES (5, 'ORD202401200001', 1, 7, 4, 4, 4, '2024-01-20 13:00:00', '2024-01-23 13:00:00', '2024-01-23 12:00:00', 1500.00, 1500.00, 3, '...');
INSERT INTO `bus_order` VALUES (6, 'ORD202401050001', 2, 2, 1, 2, 2, '2024-01-05 10:00:00', '2024-01-08 10:00:00', '2026-04-17 17:58:00', 1050.00, 997400.00, 3, '..');

-- ----------------------------
-- Table structure for bus_store
-- ----------------------------
DROP TABLE IF EXISTS `bus_store`;
CREATE TABLE `bus_store`  (
  `store_id` bigint NOT NULL AUTO_INCREMENT COMMENT '门店ID',
  `store_name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '门店名称',
  `address` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '详细地址',
  `phone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '门店联系电话',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '状态: 1-正常营业, 0-停业整顿',
  PRIMARY KEY (`store_id`) USING BTREE,
  INDEX `idx_store_status`(`status` ASC) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 11 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '门店信息表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of bus_store
-- ----------------------------
INSERT INTO `bus_store` VALUES (1, '北京朝阳门店', '北京市朝阳区建国路88号', '010-12345678', 1);
INSERT INTO `bus_store` VALUES (2, '北京海淀门店', '北京市海淀区中关村大街1号', '010-87654321', 1);
INSERT INTO `bus_store` VALUES (3, '上海浦东门店', '上海市浦东新区世纪大道100号', '021-12345678', 1);
INSERT INTO `bus_store` VALUES (4, '深圳南山门店', '深圳市南山区科技园南区', '0755-12345678', 1);
INSERT INTO `bus_store` VALUES (5, '广州天河门店', '广州市天河区天河路208号', '020-12345678', 0);

-- ----------------------------
-- Table structure for bus_vehicle
-- ----------------------------
DROP TABLE IF EXISTS `bus_vehicle`;
CREATE TABLE `bus_vehicle`  (
  `vehicle_id` bigint NOT NULL AUTO_INCREMENT COMMENT '车辆ID',
  `plate_number` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '车牌号',
  `vin` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '车架号（资产唯一防伪标识）',
  `brand_model` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '品牌及型号',
  `current_mileage` int NOT NULL DEFAULT 0 COMMENT '当前总行驶里程(km)',
  `daily_price` decimal(10, 2) NOT NULL COMMENT '日租指导价',
  `current_store_id` bigint NOT NULL COMMENT '当前停放或归属的门店ID',
  `status` tinyint(1) NOT NULL DEFAULT 0 COMMENT '0-空闲, 1-租赁中, 2-维保中, 3-报废',
  PRIMARY KEY (`vehicle_id`) USING BTREE,
  UNIQUE INDEX `uk_vehicle_plate_number`(`plate_number` ASC) USING BTREE,
  UNIQUE INDEX `uk_vehicle_vin`(`vin` ASC) USING BTREE,
  INDEX `idx_vehicle_store_id`(`current_store_id` ASC) USING BTREE,
  INDEX `idx_vehicle_status`(`status` ASC) USING BTREE,
  CONSTRAINT `fk_vehicle_store_id` FOREIGN KEY (`current_store_id`) REFERENCES `bus_store` (`store_id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 8 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '车辆资产表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of bus_vehicle
-- ----------------------------
INSERT INTO `bus_vehicle` VALUES (1, '京A12345', 'LSVAA4182E2123456', '大众帕萨特 2023款', 15000, 300.00, 1, 0);
INSERT INTO `bus_vehicle` VALUES (2, '京B23456', 'LSVBB5293F3234567', '丰田凯美瑞 2023款', 10, 350.00, 2, 0);
INSERT INTO `bus_vehicle` VALUES (3, '京C34567', 'LSVCC6304G4345678', '本田雅阁 2023款', 8000, 320.00, 2, 0);
INSERT INTO `bus_vehicle` VALUES (4, '沪A45678', 'LSVDD7415H5456789', '奔驰E级 2023款', 5000, 800.00, 3, 0);
INSERT INTO `bus_vehicle` VALUES (5, '沪B56789', 'LSVEE8526I6567890', '宝马5系 2023款', 6000, 850.00, 3, 0);
INSERT INTO `bus_vehicle` VALUES (6, '粤A67890', 'LSVFF9637J7678901', '奥迪A6L 2023款', 10000, 750.00, 4, 0);
INSERT INTO `bus_vehicle` VALUES (7, '粤B78901', 'LSVGG0748K8789012', '特斯拉Model 3 2023款', 3000, 500.00, 4, 0);

-- ----------------------------
-- Table structure for c_coupon
-- ----------------------------
DROP TABLE IF EXISTS `c_coupon`;
CREATE TABLE `c_coupon`  (
  `coupon_id` bigint NOT NULL AUTO_INCREMENT COMMENT '优惠券ID',
  `coupon_name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '优惠券名称',
  `coupon_type` tinyint(1) NOT NULL COMMENT '类型: 1-满减券, 2-折扣券, 3-新人券',
  `discount_amount` decimal(10, 2) NULL DEFAULT NULL COMMENT '减免金额（满减券）',
  `discount_rate` decimal(3, 2) NULL DEFAULT NULL COMMENT '折扣率（折扣券，如0.9表示9折）',
  `min_amount` decimal(10, 2) NOT NULL DEFAULT 0.00 COMMENT '最低消费金额',
  `total_count` int NOT NULL COMMENT '发行总数',
  `used_count` int NOT NULL DEFAULT 0 COMMENT '已使用数量',
  `start_date` datetime NOT NULL COMMENT '有效期开始',
  `end_date` datetime NOT NULL COMMENT '有效期结束',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '状态: 1-有效, 0-失效',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
  PRIMARY KEY (`coupon_id`) USING BTREE,
  INDEX `idx_coupon_status`(`status` ASC) USING BTREE,
  INDEX `idx_coupon_date`(`start_date` ASC, `end_date` ASC) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 5 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '优惠券表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of c_coupon
-- ----------------------------
INSERT INTO `c_coupon` VALUES (1, '新人专享50元券', 3, 50.00, NULL, 200.00, 1000, 120, '2024-01-01 00:00:00', '2024-12-31 23:59:59', 1, '2026-04-13 18:39:22');
INSERT INTO `c_coupon` VALUES (2, '满500减80', 1, 80.00, NULL, 500.00, 500, 45, '2024-02-01 00:00:00', '2024-02-29 23:59:59', 1, '2026-04-13 18:39:22');
INSERT INTO `c_coupon` VALUES (3, '春节9折券', 2, NULL, 0.90, 300.00, 300, 89, '2024-02-01 00:00:00', '2024-02-20 23:59:59', 1, '2026-04-13 18:39:22');
INSERT INTO `c_coupon` VALUES (4, '周末特惠券', 1, 30.00, NULL, 200.00, 2000, 567, '2024-01-01 00:00:00', '2024-12-31 23:59:59', 1, '2026-04-13 18:39:22');

-- ----------------------------
-- Table structure for c_order
-- ----------------------------
DROP TABLE IF EXISTS `c_order`;
CREATE TABLE `c_order`  (
  `order_id` bigint NOT NULL AUTO_INCREMENT COMMENT '订单ID',
  `order_sn` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '订单编号',
  `user_id` bigint NOT NULL COMMENT 'C端用户ID',
  `bus_order_id` bigint NULL DEFAULT NULL COMMENT '关联的B端订单ID（支付成功后生成）',
  `vehicle_id` bigint NOT NULL COMMENT '车辆ID',
  `pickup_store_id` bigint NOT NULL COMMENT '取车门店ID',
  `return_store_id` bigint NOT NULL COMMENT '还车门店ID',
  `start_date` datetime NOT NULL COMMENT '起租时间',
  `end_date` datetime NOT NULL COMMENT '预计结束时间',
  `rental_days` int NOT NULL COMMENT '租赁天数',
  `daily_price` decimal(10, 2) NOT NULL COMMENT '日租金（下单时的价格）',
  `total_price` decimal(10, 2) NOT NULL COMMENT '预估总价',
  `deposit` decimal(10, 2) NOT NULL DEFAULT 0.00 COMMENT '押金',
  `status` tinyint(1) NOT NULL DEFAULT 0 COMMENT '0-待支付, 1-已支付待取车, 2-租赁中, 3-待评价, 4-已完成, 5-已取消, 6-已退款',
  `payment_method` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '支付方式: ALIPAY-支付宝, WECHAT-微信, CARD-银行卡',
  `payment_time` datetime NULL DEFAULT NULL COMMENT '支付时间',
  `cancel_reason` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '取消原因',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
  `updated_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT '更新时间',
  PRIMARY KEY (`order_id`) USING BTREE,
  UNIQUE INDEX `uk_order_sn`(`order_sn` ASC) USING BTREE,
  INDEX `idx_order_user_id`(`user_id` ASC) USING BTREE,
  INDEX `idx_order_bus_order_id`(`bus_order_id` ASC) USING BTREE,
  INDEX `idx_order_vehicle_id`(`vehicle_id` ASC) USING BTREE,
  INDEX `idx_order_status`(`status` ASC) USING BTREE,
  INDEX `idx_order_created_at`(`created_at` ASC) USING BTREE,
  INDEX `fk_c_order_pickup_store`(`pickup_store_id` ASC) USING BTREE,
  INDEX `fk_c_order_return_store`(`return_store_id` ASC) USING BTREE,
  CONSTRAINT `fk_c_order_bus_order_id` FOREIGN KEY (`bus_order_id`) REFERENCES `bus_order` (`order_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_c_order_pickup_store` FOREIGN KEY (`pickup_store_id`) REFERENCES `bus_store` (`store_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_c_order_return_store` FOREIGN KEY (`return_store_id`) REFERENCES `bus_store` (`store_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_c_order_user_id` FOREIGN KEY (`user_id`) REFERENCES `c_user` (`user_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_c_order_vehicle_id` FOREIGN KEY (`vehicle_id`) REFERENCES `bus_vehicle` (`vehicle_id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 6 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = 'C端订单表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of c_order
-- ----------------------------
INSERT INTO `c_order` VALUES (1, 'C202401150001', 1, 1, 3, 2, 2, '2024-01-15 10:00:00', '2024-01-18 10:00:00', 3, 320.00, 960.00, 1000.00, 4, 'ALIPAY', '2024-01-14 15:30:00', NULL, '2026-04-13 18:39:22', '2026-04-13 18:39:22');
INSERT INTO `c_order` VALUES (2, 'C202402010001', 2, 2, 1, 1, 1, '2024-02-01 14:00:00', '2024-02-05 14:00:00', 4, 300.00, 1200.00, 1000.00, 1, 'WECHAT', '2024-01-31 20:00:00', NULL, '2026-04-13 18:39:22', '2026-04-13 18:39:22');
INSERT INTO `c_order` VALUES (3, 'C202402100001', 4, 3, 4, 3, 3, '2024-02-10 09:00:00', '2024-02-12 09:00:00', 2, 800.00, 1600.00, 2000.00, 3, 'ALIPAY', '2024-02-09 18:00:00', NULL, '2026-04-13 18:39:22', '2026-04-13 18:39:22');
INSERT INTO `c_order` VALUES (4, 'C202402150001', 5, 4, 6, 4, 4, '2024-02-15 11:00:00', '2024-02-20 11:00:00', 5, 750.00, 3750.00, 2000.00, 2, 'WECHAT', '2024-02-14 16:00:00', NULL, '2026-04-13 18:39:22', '2026-04-13 18:39:22');
INSERT INTO `c_order` VALUES (5, 'C202402200001', 1, NULL, 7, 4, 4, '2024-02-20 10:00:00', '2024-02-23 10:00:00', 3, 500.00, 1500.00, 1500.00, 0, NULL, NULL, NULL, '2026-04-13 18:39:22', '2026-04-13 18:39:22');

-- ----------------------------
-- Table structure for c_order_review
-- ----------------------------
DROP TABLE IF EXISTS `c_order_review`;
CREATE TABLE `c_order_review`  (
  `review_id` bigint NOT NULL AUTO_INCREMENT COMMENT '评价ID',
  `order_id` bigint NOT NULL COMMENT '订单ID',
  `user_id` bigint NOT NULL COMMENT '用户ID',
  `vehicle_id` bigint NOT NULL COMMENT '车辆ID',
  `rating` tinyint(1) NOT NULL COMMENT '评分: 1-5星',
  `content` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '评价内容',
  `images` text CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL COMMENT '评价图片URL列表（JSON数组）',
  `reply` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '商家回复',
  `reply_time` datetime NULL DEFAULT NULL COMMENT '回复时间',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '评价时间',
  PRIMARY KEY (`review_id`) USING BTREE,
  UNIQUE INDEX `uk_review_order_id`(`order_id` ASC) USING BTREE,
  INDEX `idx_review_user_id`(`user_id` ASC) USING BTREE,
  INDEX `idx_review_vehicle_id`(`vehicle_id` ASC) USING BTREE,
  INDEX `idx_review_rating`(`rating` ASC) USING BTREE,
  CONSTRAINT `fk_review_order_id` FOREIGN KEY (`order_id`) REFERENCES `c_order` (`order_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_review_user_id` FOREIGN KEY (`user_id`) REFERENCES `c_user` (`user_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_review_vehicle_id` FOREIGN KEY (`vehicle_id`) REFERENCES `bus_vehicle` (`vehicle_id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 3 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '订单评价表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of c_order_review
-- ----------------------------
INSERT INTO `c_order_review` VALUES (1, 1, 1, 3, 5, '车况很好，服务态度也不错，下次还会选择！', NULL, '感谢您的好评，期待再次为您服务！', '2024-01-19 10:00:00', '2026-04-13 18:39:22');
INSERT INTO `c_order_review` VALUES (2, 3, 4, 4, 4, '车很新，开起来很舒服，就是还车时等了一会儿。', NULL, '感谢反馈，我们会优化还车流程。', '2024-02-13 09:00:00', '2026-04-13 18:39:22');

-- ----------------------------
-- Table structure for c_user
-- ----------------------------
DROP TABLE IF EXISTS `c_user`;
CREATE TABLE `c_user`  (
  `user_id` bigint NOT NULL AUTO_INCREMENT COMMENT '用户ID',
  `phone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '手机号（登录账号）',
  `password` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '登录密码',
  `nickname` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '昵称',
  `avatar` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '头像URL',
  `customer_id` bigint NULL DEFAULT NULL COMMENT '关联的B端客户档案ID（实名认证后生成）',
  `is_verified` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否实名认证: 0-未认证, 1-已认证',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '状态: 1-正常, 0-禁用',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '注册时间',
  `updated_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT '更新时间',
  PRIMARY KEY (`user_id`) USING BTREE,
  UNIQUE INDEX `uk_user_phone`(`phone` ASC) USING BTREE,
  INDEX `idx_user_customer_id`(`customer_id` ASC) USING BTREE,
  CONSTRAINT `fk_user_customer_id` FOREIGN KEY (`customer_id`) REFERENCES `bus_customer` (`customer_id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 8 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = 'C端用户表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of c_user
-- ----------------------------
INSERT INTO `c_user` VALUES (1, '13900000001', '123456', '小明', NULL, 1, 1, 1, '2026-04-13 18:39:22', '2026-04-17 17:42:34');
INSERT INTO `c_user` VALUES (2, '13900000002', '123456', '小红', NULL, 2, 1, 1, '2026-04-13 18:39:22', '2026-04-17 17:43:10');
INSERT INTO `c_user` VALUES (3, '13900000003', '123456', '小刚', NULL, NULL, 0, 1, '2026-04-13 18:39:22', '2026-04-17 17:42:44');
INSERT INTO `c_user` VALUES (4, '13900000004', '123456', '小美', NULL, 4, 1, 1, '2026-04-13 18:39:22', '2026-04-17 17:42:49');
INSERT INTO `c_user` VALUES (5, '13900000005', '123456', '小李', NULL, 5, 1, 1, '2026-04-13 18:39:22', '2026-04-17 17:42:54');
INSERT INTO `c_user` VALUES (7, '19140838906', '123456', 'xxzx', NULL, NULL, 0, 1, '2026-04-15 21:05:45', '2026-04-15 21:05:45');

-- ----------------------------
-- Table structure for c_user_coupon
-- ----------------------------
DROP TABLE IF EXISTS `c_user_coupon`;
CREATE TABLE `c_user_coupon`  (
  `user_coupon_id` bigint NOT NULL AUTO_INCREMENT COMMENT '用户优惠券ID',
  `user_id` bigint NOT NULL COMMENT '用户ID',
  `coupon_id` bigint NOT NULL COMMENT '优惠券ID',
  `order_id` bigint NULL DEFAULT NULL COMMENT '使用的订单ID',
  `status` tinyint(1) NOT NULL DEFAULT 0 COMMENT '状态: 0-未使用, 1-已使用, 2-已过期',
  `received_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '领取时间',
  `used_at` datetime NULL DEFAULT NULL COMMENT '使用时间',
  PRIMARY KEY (`user_coupon_id`) USING BTREE,
  INDEX `idx_user_coupon_user_id`(`user_id` ASC) USING BTREE,
  INDEX `idx_user_coupon_coupon_id`(`coupon_id` ASC) USING BTREE,
  INDEX `idx_user_coupon_status`(`status` ASC) USING BTREE,
  INDEX `fk_user_coupon_order_id`(`order_id` ASC) USING BTREE,
  CONSTRAINT `fk_user_coupon_coupon_id` FOREIGN KEY (`coupon_id`) REFERENCES `c_coupon` (`coupon_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_user_coupon_order_id` FOREIGN KEY (`order_id`) REFERENCES `c_order` (`order_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_user_coupon_user_id` FOREIGN KEY (`user_id`) REFERENCES `c_user` (`user_id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 8 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '用户优惠券表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of c_user_coupon
-- ----------------------------
INSERT INTO `c_user_coupon` VALUES (1, 1, 1, 1, 1, '2026-04-13 18:39:22', '2024-01-14 15:30:00');
INSERT INTO `c_user_coupon` VALUES (2, 2, 2, NULL, 0, '2026-04-13 18:39:22', NULL);
INSERT INTO `c_user_coupon` VALUES (3, 3, 1, NULL, 0, '2026-04-13 18:39:22', NULL);
INSERT INTO `c_user_coupon` VALUES (4, 4, 3, 3, 1, '2026-04-13 18:39:22', '2024-02-09 18:00:00');
INSERT INTO `c_user_coupon` VALUES (5, 5, 4, NULL, 0, '2026-04-13 18:39:22', NULL);
INSERT INTO `c_user_coupon` VALUES (6, 1, 4, NULL, 0, '2026-04-13 18:39:22', NULL);
INSERT INTO `c_user_coupon` VALUES (7, 2, 3, NULL, 2, '2026-04-13 18:39:22', NULL);

-- ----------------------------
-- Table structure for c_user_favorite
-- ----------------------------
DROP TABLE IF EXISTS `c_user_favorite`;
CREATE TABLE `c_user_favorite`  (
  `favorite_id` bigint NOT NULL AUTO_INCREMENT COMMENT '收藏ID',
  `user_id` bigint NOT NULL COMMENT '用户ID',
  `vehicle_id` bigint NOT NULL COMMENT '车辆ID',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '收藏时间',
  PRIMARY KEY (`favorite_id`) USING BTREE,
  UNIQUE INDEX `uk_favorite_user_vehicle`(`user_id` ASC, `vehicle_id` ASC) USING BTREE,
  INDEX `idx_favorite_user_id`(`user_id` ASC) USING BTREE,
  INDEX `idx_favorite_vehicle_id`(`vehicle_id` ASC) USING BTREE,
  CONSTRAINT `fk_favorite_user_id` FOREIGN KEY (`user_id`) REFERENCES `c_user` (`user_id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_favorite_vehicle_id` FOREIGN KEY (`vehicle_id`) REFERENCES `bus_vehicle` (`vehicle_id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 6 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '用户收藏表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of c_user_favorite
-- ----------------------------
INSERT INTO `c_user_favorite` VALUES (1, 1, 4, '2026-04-13 18:39:22');
INSERT INTO `c_user_favorite` VALUES (2, 1, 6, '2026-04-13 18:39:22');
INSERT INTO `c_user_favorite` VALUES (3, 2, 7, '2026-04-13 18:39:22');
INSERT INTO `c_user_favorite` VALUES (4, 4, 1, '2026-04-13 18:39:22');
INSERT INTO `c_user_favorite` VALUES (5, 5, 4, '2026-04-13 18:39:22');

-- ----------------------------
-- Table structure for c_user_verification
-- ----------------------------
DROP TABLE IF EXISTS `c_user_verification`;
CREATE TABLE `c_user_verification`  (
  `verification_id` bigint NOT NULL AUTO_INCREMENT COMMENT '认证ID',
  `user_id` bigint NOT NULL COMMENT '用户ID',
  `real_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '真实姓名',
  `id_card` varchar(18) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '身份证号',
  `driver_license` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '驾驶证档案号',
  `id_card_front` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '身份证正面照片URL',
  `id_card_back` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '身份证反面照片URL',
  `driver_license_photo` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '驾驶证照片URL',
  `status` tinyint(1) NOT NULL DEFAULT 0 COMMENT '认证状态: 0-待审核, 1-已通过, 2-已拒绝',
  `reject_reason` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NULL DEFAULT NULL COMMENT '拒绝原因',
  `verified_at` datetime NULL DEFAULT NULL COMMENT '审核通过时间',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '提交时间',
  PRIMARY KEY (`verification_id`) USING BTREE,
  INDEX `idx_verification_user_id`(`user_id` ASC) USING BTREE,
  INDEX `idx_verification_status`(`status` ASC) USING BTREE,
  CONSTRAINT `fk_verification_user_id` FOREIGN KEY (`user_id`) REFERENCES `c_user` (`user_id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 5 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '用户实名认证记录表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of c_user_verification
-- ----------------------------
INSERT INTO `c_user_verification` VALUES (1, 1, '张三', '110101199001011234', 'D110101199001011234', NULL, NULL, NULL, 1, NULL, '2024-01-10 10:00:00', '2026-04-13 18:39:22');
INSERT INTO `c_user_verification` VALUES (2, 2, '李四', '110101199002022345', 'D110101199002022345', NULL, NULL, NULL, 1, NULL, '2024-01-11 11:00:00', '2026-04-13 18:39:22');
INSERT INTO `c_user_verification` VALUES (3, 3, '王五', '110101199003033456', 'D110101199003033456', NULL, NULL, NULL, 0, NULL, NULL, '2026-04-13 18:39:22');
INSERT INTO `c_user_verification` VALUES (4, 4, '赵六', '310101199004044567', 'D310101199004044567', NULL, NULL, NULL, 1, NULL, '2024-01-12 12:00:00', '2026-04-13 18:39:22');

-- ----------------------------
-- Table structure for sys_admin
-- ----------------------------
DROP TABLE IF EXISTS `sys_admin`;
CREATE TABLE `sys_admin`  (
  `admin_id` bigint NOT NULL AUTO_INCREMENT COMMENT '员工/账号ID',
  `username` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '登录账号',
  `password` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '密码哈希值',
  `real_name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL COMMENT '员工真实姓名',
  `store_id` bigint NULL DEFAULT NULL COMMENT '所属门店ID（总部员工为空）',
  `role` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL DEFAULT 'STAFF' COMMENT '角色: ADMIN-超管, MANAGER-店长, STAFF-店员',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '状态: 1-在职/正常, 0-离职/禁用',
  PRIMARY KEY (`admin_id`) USING BTREE,
  UNIQUE INDEX `uk_admin_username`(`username` ASC) USING BTREE,
  INDEX `idx_admin_store_id`(`store_id` ASC) USING BTREE,
  INDEX `idx_admin_status`(`status` ASC) USING BTREE,
  CONSTRAINT `fk_admin_store_id` FOREIGN KEY (`store_id`) REFERENCES `bus_store` (`store_id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 7 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '员工/管理员表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_admin
-- ----------------------------
INSERT INTO `sys_admin` VALUES (1, 'admin', '$2a$10$N.zmdr9k7uOCQb376NoUnuTJ8iAt6Z5EHsM8lE9lBOsl7iAt6Z5EH', '系统管理员', NULL, 'ADMIN', 1);
INSERT INTO `sys_admin` VALUES (2, 'manager_bj', '$2a$10$N.zmdr9k7uOCQb376NoUnuTJ8iAt6Z5EHsM8lE9lBOsl7iAt6Z5EH', '张经理', 1, 'MANAGER', 1);
INSERT INTO `sys_admin` VALUES (3, 'staff_bj_01', '$2a$10$N.zmdr9k7uOCQb376NoUnuTJ8iAt6Z5EHsM8lE9lBOsl7iAt6Z5EH', '李店员', 1, 'STAFF', 1);
INSERT INTO `sys_admin` VALUES (4, 'manager_sh', '$2a$10$N.zmdr9k7uOCQb376NoUnuTJ8iAt6Z5EHsM8lE9lBOsl7iAt6Z5EH', '王经理', 3, 'MANAGER', 1);
INSERT INTO `sys_admin` VALUES (5, 'staff_sh_01', '$2a$10$N.zmdr9k7uOCQb376NoUnuTJ8iAt6Z5EHsM8lE9lBOsl7iAt6Z5EH', '赵店员', 3, 'STAFF', 1);

SET FOREIGN_KEY_CHECKS = 1;
