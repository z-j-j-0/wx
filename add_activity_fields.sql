-- 添加活动新字段
USE zlink_xunchi5;

-- 添加活动地点字段
ALTER TABLE `Activities` ADD COLUMN `Location` VARCHAR(500) NULL DEFAULT NULL COMMENT '活动地点' AFTER `ActivityContent`;

-- 添加原价字段
ALTER TABLE `Activities` ADD COLUMN `OriginalPrice` DECIMAL(18,2) NULL DEFAULT NULL COMMENT '原价' AFTER `Location`;

-- 添加价格字段
ALTER TABLE `Activities` ADD COLUMN `Price` DECIMAL(18,2) NOT NULL DEFAULT 0 COMMENT '价格' AFTER `OriginalPrice`;

-- 添加活动状态字段
ALTER TABLE `Activities` ADD COLUMN `Status` INT NOT NULL DEFAULT 0 COMMENT '活动状态：0-未开始，1-进行中，2-已结束' AFTER `Price`;

-- 添加名额总数字段
ALTER TABLE `Activities` ADD COLUMN `TotalCount` INT NOT NULL DEFAULT 100 COMMENT '名额总数' AFTER `Status`;

-- 记录迁移历史
INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260505182339_AddActivityFields', '8.0.11')
ON DUPLICATE KEY UPDATE `ProductVersion` = '8.0.11';
