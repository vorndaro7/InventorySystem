START TRANSACTION;
CREATE TABLE `audit_logs` (
    `id` int NOT NULL AUTO_INCREMENT,
    `created_at` datetime NOT NULL,
    `user_id` varchar(255) CHARACTER SET utf8mb4 NULL,
    `user_name` varchar(256) CHARACTER SET utf8mb4 NULL,
    `action` varchar(16) CHARACTER SET utf8mb4 NOT NULL,
    `entity_name` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `entity_id` int NULL,
    `entity_label` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
    `changes` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_audit_logs` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE INDEX `ix_audit_logs_created_at` ON `audit_logs` (`created_at`);

CREATE INDEX `ix_audit_logs_entity_name_entity_id` ON `audit_logs` (`entity_name`, `entity_id`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261224093137_AddAuditLogs', '9.0.17');

COMMIT;

