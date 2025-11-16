CREATE TABLE `votes` (
	`id` INT(10) UNSIGNED NOT NULL AUTO_INCREMENT,
	`name` VARCHAR(100) NOT NULL COLLATE 'utf8mb3_general_ci',
	`url` TEXT NOT NULL COLLATE 'utf8mb3_general_ci',
	`time` INT(10) UNSIGNED NOT NULL,
	`points` INT(10) UNSIGNED NOT NULL,
	`image` TEXT NOT NULL COLLATE 'utf8mb3_general_ci',
	PRIMARY KEY (`id`) USING BTREE
) COLLATE='utf8mb3_general_ci' ENGINE=MyISAM;
