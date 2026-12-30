-- Active: 1779101843716@@127.0.0.1@3306@mmblog
-- ============================================================
-- 数据库：MMBlog
-- 引擎：InnoDB / 字符集：utf8mb4 / 排序规则：utf8mb4_unicode_ci
-- ============================================================

CREATE DATABASE IF NOT EXISTS `MMBlog` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE `MMBlog`;

-- ============================================================
-- 1. 用户表
-- ============================================================
CREATE TABLE `user` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT COMMENT '用户ID',
    `account` varchar(20) NOT NULL DEFAULT 'rainbow_001' COMMENT 'RainbowID(对外展示的唯一编号)',
    `user_name` varchar(20) NOT NULL DEFAULT 'rainbow_user' COMMENT '用户名',
    `user_password` varchar(255) NOT NULL COMMENT '密码(加密存储)',
    `user_phone` char(11) DEFAULT NULL COMMENT '手机号',
    `user_email` varchar(30) NOT NULL COMMENT '邮箱',
    `user_img` varchar(100) DEFAULT 'default_avatar.jpg' COMMENT '头像URL/路径',
    `permission_level` varchar(10) NOT NULL DEFAULT 'v1' COMMENT '权限等级: v1-普通用户 admin-管理员',
    `security_question` varchar(200) DEFAULT NULL COMMENT '密保问题',
    `security_answer` varchar(200) DEFAULT NULL COMMENT '密保答案',
    `is_deleted` tinyint NOT NULL DEFAULT '0' COMMENT '逻辑删除: 0-正常 1-删除',
    `create_time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
    `update_time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT '更新时间',
    `ext_attr1` varchar(255) DEFAULT NULL COMMENT '扩展字段1',
    `ext_attr2` varchar(255) DEFAULT NULL COMMENT '扩展字段2',
    `ext_attr3` varchar(255) DEFAULT NULL COMMENT '扩展字段3',
    PRIMARY KEY (`id`) COMMENT '主键ID',
    UNIQUE KEY `udx_account` (`account`) COMMENT 'RainbowID唯一索引',
    UNIQUE KEY `udx_user_name` (`user_name`) COMMENT '用户名唯一索引',
    UNIQUE KEY `udx_user_email` (`user_email`) COMMENT '邮箱唯一索引',
    KEY `idx_permission_level` (`permission_level`) COMMENT '权限等级普通索引',
    KEY `idx_user_status` (
        `is_deleted`,
        `permission_level`
    ) COMMENT '复合状态索引(删除标记+权限等级)'
) ENGINE = InnoDB AUTO_INCREMENT = 9 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '用户表';

-- ============================================================
-- 2. 博客表
-- ============================================================
CREATE TABLE `blogs` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT COMMENT '博客ID',
    `user_id` bigint unsigned NOT NULL COMMENT '作者用户ID(关联 user.id)',
    `title` varchar(255) NOT NULL COMMENT '博客标题',
    `summary` varchar(100) DEFAULT NULL COMMENT '博客摘要内容',
    `content` text NOT NULL COMMENT '博客正文内容',
    `view_count` int unsigned NOT NULL DEFAULT '0' COMMENT '浏览量',
    `like_count` int unsigned NOT NULL DEFAULT '0' COMMENT '点赞数',
    `is_deleted` tinyint NOT NULL DEFAULT '0' COMMENT '逻辑删除: 0-正常 1-删除',
    `create_time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
    `update_time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT '更新时间',
    `ext_attr1` varchar(255) DEFAULT NULL COMMENT '扩展字段1',
    `ext_attr2` varchar(255) DEFAULT NULL COMMENT '扩展字段2',
    `ext_attr3` varchar(255) DEFAULT NULL COMMENT '扩展字段3',
    PRIMARY KEY (`id`) COMMENT '主键ID',
    KEY `idx_user_id` (`user_id`) COMMENT '作者用户ID索引',
    KEY `idx_create_time` (`create_time`) COMMENT '创建时间索引(按时间排序/范围查)',
    KEY `idx_blog_status` (`is_deleted`, `create_time`) COMMENT '复合索引(未删除博客按时间排序)',
    FULLTEXT KEY `ft_title_content` (`title`, `content`) COMMENT '标题+正文全文索引(中文建议 WITH PARSER ngram)',
    CONSTRAINT `fk_blog_user` FOREIGN KEY (`user_id`) REFERENCES `user` (`id`) ON DELETE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 10 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '博客表';

-- ============================================================
-- 3. 博客标签表（标签实体表）
-- ============================================================
CREATE TABLE `blog_tag` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT COMMENT '标签ID',
    `user_id` bigint unsigned NOT NULL COMMENT '创建者用户ID(关联 user.id)',
    `tag_name` varchar(20) NOT NULL COMMENT '标签名称(全局唯一)',
    `tag_color` varchar(7) NOT NULL COMMENT '标签颜色(如 #FF8800)',
    `tag_icon` varchar(100) NOT NULL COMMENT '标签图标URL/类名',
    `tag_description` varchar(200) NOT NULL COMMENT '标签描述',
    `tag_status` tinyint NOT NULL DEFAULT '1' COMMENT '启用状态: 0-禁用 1-启用',
    `is_deleted` tinyint NOT NULL DEFAULT '0' COMMENT '逻辑删除: 0-正常 1-删除',
    `create_time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
    `update_time` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT '更新时间',
    `ext_attr1` varchar(255) DEFAULT NULL COMMENT '扩展字段1',
    `ext_attr2` varchar(255) DEFAULT NULL COMMENT '扩展字段2',
    `ext_attr3` varchar(255) DEFAULT NULL COMMENT '扩展字段3',
    PRIMARY KEY (`id`) COMMENT '主键ID',
    UNIQUE KEY `udx_tag_name` (`tag_name`) COMMENT '标签名唯一索引',
    KEY `idx_user_id` (`user_id`) COMMENT '创建者用户ID索引',
    KEY `idx_tag_status` (`tag_status`) COMMENT '启用状态索引',
    KEY `idx_tag_global_status` (`is_deleted`, `tag_status`) COMMENT '复合状态索引(删除标记+启用状态)',
    CONSTRAINT `fk_blog_tag_user` FOREIGN KEY (`user_id`) REFERENCES `user` (`id`) ON DELETE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 10008 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '博客标签表';

-- ============================================================
-- 4. 博客-标签关联表（多对多）
--    ⚠ 注意：外键引用的是 blog_tag，不是 tags
-- ============================================================
CREATE TABLE `blog_tags` (
    `blog_id` bigint unsigned NOT NULL COMMENT '博客ID(关联 blogs.id)',
    `tag_id` bigint unsigned NOT NULL COMMENT '标签ID(关联 blog_tag.id)',
    PRIMARY KEY (`blog_id`, `tag_id`) COMMENT '复合主键(博客ID+标签ID)',
    KEY `idx_tag_id` (`tag_id`) COMMENT '标签ID索引(反向查某标签下所有博客)',
    CONSTRAINT `fk_bt_blog` FOREIGN KEY (`blog_id`) REFERENCES `blogs` (`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_bt_tag` FOREIGN KEY (`tag_id`) REFERENCES `blog_tag` (`id`) ON DELETE CASCADE
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '博客-标签关联表(多对多)';

INSERT INTO
    `blog_tag` (
        `user_id`,
        `tag_name`,
        `tag_color`,
        `tag_icon`,
        `tag_description`,
        `tag_status`,
        `is_deleted`
    )
VALUES (
        1,
        'Java',
        '#E76F00',
        'icon-java',
        'Java 后端开发与技术分享',
        1,
        0
    ),
    (
        1,
        'Python',
        '#3776AB',
        'icon-python',
        'Python 编程与实战经验',
        1,
        0
    ),
    (
        1,
        '前端',
        '#61DAFB',
        'icon-frontend',
        '前端开发、框架与界面设计',
        1,
        0
    ),
    (
        1,
        '后端',
        '#6DB33F',
        'icon-backend',
        '后端架构、服务端开发与性能优化',
        1,
        0
    ),
    (
        1,
        '数据库',
        '#00758F',
        'icon-database',
        '数据库设计、SQL 与调优',
        1,
        0
    ),
    (
        1,
        '算法',
        '#8E44AD',
        'icon-algorithm',
        '算法学习、数据结构与刷题记录',
        1,
        0
    ),
    (
        1,
        '云原生',
        '#2496ED',
        'icon-cloud',
        '云原生、容器与 Kubernetes',
        1,
        0
    ),
    (
        1,
        '人工智能',
        '#FF6F00',
        'icon-ai',
        '人工智能、机器学习与大模型',
        1,
        0
    ),
    (
        1,
        '开源',
        '#3DA639',
        'icon-opensource',
        '开源项目与社区参与记录',
        1,
        0
    ),
    (
        1,
        '运维',
        '#F39C12',
        'icon-ops',
        '运维、部署与自动化实践',
        1,
        0
    ),
    (
        1,
        '生活',
        '#FF8800',
        'icon-life',
        '日常生活记录与个人感悟',
        1,
        0
    ),
    (
        1,
        '旅行',
        '#1ABC9C',
        'icon-travel',
        '旅行见闻、攻略与路线分享',
        1,
        0
    ),
    (
        1,
        '美食',
        '#E67E22',
        'icon-food',
        '美食探店、菜谱与烹饪记录',
        1,
        0
    ),
    (
        1,
        '读书',
        '#9B59B6',
        'icon-reading',
        '读书笔记与书单推荐',
        1,
        0
    ),
    (
        1,
        '电影',
        '#34495E',
        'icon-movie',
        '电影观后感与影视推荐',
        1,
        0
    ),
    (
        1,
        '摄影',
        '#2C3E50',
        'icon-photo',
        '摄影技巧、作品与器材分享',
        1,
        0
    ),
    (
        1,
        '健身',
        '#27AE60',
        'icon-fitness',
        '健身计划、运动记录与健康生活',
        1,
        0
    ),
    (
        1,
        '职场',
        '#2980B9',
        'icon-career',
        '职场经验、效率与成长思考',
        1,
        0
    ),
    (
        1,
        '教育',
        '#16A085',
        'icon-education',
        '教育学习、课程与知识分享',
        1,
        0
    ),
    (
        1,
        '随笔',
        '#7F8C8D',
        'icon-essay',
        '随笔记录、思考与灵感碎片',
        1,
        0
    );

INSERT INTO
    `blog_tags` (`blog_id`, `tag_id`)
VALUES (1, 10008), -- 博客 1：技术为主 -- Java
    (1, 10011), -- 后端
    (1, 10012), -- 数据库
    (1, 10025), -- 职场
    (2, 10009), -- 博客 2：Python + AI -- Python
    (2, 10013), -- 算法
    (2, 10015), -- 人工智能
    (2, 10016), -- 开源
    (3, 10010), -- 博客 3：前端 + 云原生 -- 前端
    (3, 10011), -- 后端
    (3, 10014), -- 云原生
    (3, 10016), -- 开源
    (4, 10018), -- 博客 4：生活旅行 -- 生活
    (4, 10019), -- 旅行
    (4, 10020), -- 美食
    (4, 10023), -- 摄影
    (5, 10021), -- 博客 5：读书电影随笔 -- 读书
    (5, 10022), -- 电影
    (5, 10027), -- 随笔
    (5, 10018), -- 生活
    (7, 10017), -- 博客 7：运维云原生 -- 运维
    (7, 10014), -- 云原生
    (7, 10012), -- 数据库
    (7, 10016), -- 开源
    (9, 10013), -- 博客 9：算法 AI -- 算法
    (9, 10015), -- 人工智能
    (9, 10009), -- Python
    (9, 10016);
-- 开源