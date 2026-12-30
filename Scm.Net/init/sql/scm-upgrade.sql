/* Ver:1 */

/* Ver:2 */

/* Ver:3 */
update [scm_sys_menu] set [layout]='console' where [uri]!='/desktop';

/* Ver:4 */
delete from [scm_sys_dic_detail] where [dic_header_id]='1633985708890918912';
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('1633985824104255488','1633985708890918912','0','默认','0','1','0','1',NULL,'1','2','20230310175449','1260380358965334016','20230310081913','1260380358965334016');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('1633986013477081088','1633985708890918912','10','网页端','10','1','0','1',NULL,'1','1','20230310175450','1260380358965334016','20230310081958','1260380358965334016');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('1633986472875003904','1633985708890918912','11','Chrome','11','1','0','11',NULL,'1','2','1776152512306','1000000000000001001','20230310082147','1260380358965334016');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('1633986622896869376','1633985708890918912','12','Firefox','12','1','0','12',NULL,'1','2','1776152527745','1000000000000001001','20230310082223','1260380358965334016');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('1633986692694282240','1633985708890918912','13','Edge','13','1','0','13',NULL,'1','2','1776152540191','1000000000000001001','20230310082240','1260380358965334016');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('1633986761938046976','1633985708890918912','20','Windows桌面','20','1','0','20',NULL,'1','1','1776152569609','1000000000000001001','20230310082256','1260380358965334016');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('2043958205998043136','1633985708890918912','30','Linux桌面','30','1','0','30',NULL,'0','1','1776152585874','1000000000000001001','1776152585874','1000000000000001001');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('2043958263665528832','1633985708890918912','40','MacOS桌面','40','1','0','40',NULL,'0','1','1776152599623','1000000000000001001','1776152599623','1000000000000001001');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('2043958350928023552','1633985708890918912','50','安卓移动','50','1','0','50',NULL,'0','1','1776152620428','1000000000000001001','1776152620428','1000000000000001001');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('2043958432888918016','1633985708890918912','60','苹果移动','60','1','0','60',NULL,'0','1','1776152639969','1000000000000001001','1776152639969','1000000000000001001');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('2043958541739495424','1633985708890918912','70','鸿蒙移动','70','1','0','70',NULL,'0','1','1776152665921','1000000000000001001','1776152665921','1000000000000001001');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('2043958592549294080','1633985708890918912','80','小程序','80','1','0','80',NULL,'0','1','1776152678035','1000000000000001001','1776152678035','1000000000000001001');
insert into [scm_sys_dic_detail]([id],[dic_header_id],[codec],[namec],[value],[tag],[cat],[od],[remark],[row_delete],[row_status],[update_time],[update_user],[create_time],[create_user]) values ('2043958624723800064','1633985708890918912','90','其它','90','1','0','90',NULL,'0','1','1776152685706','1000000000000001001','1776152685706','1000000000000001001');

update [scm_sys_menu] set [view]='home/console' where [id]='1000000000000001101';
update [scm_sys_menu] set [view]='home/console/favorites' where [id]='1000000000000001200';
update [scm_sys_menu] set [view]='home/console/profiles' where [id]='1000000000000001300';
update [scm_sys_menu] set [view]='home/console/unitinfo' where [id]='1000000000000001310';
update [scm_sys_menu] set [view]='home/console/userinfo' where [id]='1000000000000001320';
update [scm_sys_menu] set [view]='home/console/oauth' where [id]='1000000000000001330';
update [scm_sys_menu] set [view]='home/console/otp' where [id]='1000000000000001340';
update [scm_sys_menu] set [od] = [od] + 1 where [od] > 2;
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001103,10,1,'zh-cn','monitor','大屏幕','sc-menu-line',1000000000000001000,'/monitor',2,3,1,1,0,1,NULL,NULL,'home/monitor',NULL,'monitor',1,1,1778556492751,1000000000000000001,1778556494591,1000000000000000001);

/*
 * Ver:5
 * Date:2026-05-12
 */
ALTER TABLE [scm_sys_menu] ADD COLUMN [layout1] INT;
UPDATE [scm_sys_menu] SET [layout1]=1 WHERE [layout]='console';
UPDATE [scm_sys_menu] SET [layout1]=2 WHERE [layout]='desktop';
UPDATE [scm_sys_menu] SET [layout1]=3 WHERE [layout]='monitor';
ALTER TABLE [scm_sys_menu] DROP COLUMN [layout];
ALTER TABLE [scm_sys_menu] RENAME COLUMN [layout1] TO [layout];

INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055888578361298944,10,1,'zh-cn','desktop','云桌面','',1000000000000000001,'/home/desktop',1,54,1,1,0,1,NULL,NULL,NULL,NULL,'2',1,1,1778997008301,1000000000000001030,1778997042905,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055889266013245440,10,1,'zh-cn','app-files','云空间','ms-computer',2055888578361298944,'/File',1,55,1,1,0,1,NULL,NULL,'Files',NULL,'2',1,1,1778997172250,1000000000000001030,1778997318698,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055889958178263040,10,1,'zh-cn','app-browser','浏览器','ms-language',2055888578361298944,'/Browser',1,57,1,1,0,1,NULL,NULL,'Browser',NULL,'2',1,1,1778997337275,1000000000000001030,1778997350608,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055914674431594496,10,1,'zh-cn','app-layout','环境','ms-grid_view',2055888578361298944,'/env',1,58,1,1,0,1,NULL,NULL,NULL,NULL,'2',1,1,1779003230089,1000000000000001030,1779003262155,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055914861174591488,10,1,'zh-cn','app-meida','多媒体','ms-videocam',2055888578361298944,'/media',1,59,1,1,0,1,NULL,NULL,NULL,NULL,'2',1,1,1779003274612,1000000000000001030,1779003293362,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055914991915241472,10,1,'zh-cn','app-media-image','图像','ms-photo_library',2055914861174591488,'/image',1,60,1,1,0,1,NULL,NULL,'Image',NULL,'2',1,1,1779003305783,1000000000000001030,1779003336698,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055915136400625664,10,1,'zh-cn','app-media-audio','音频','ms-music_note',2055914861174591488,'/audio',1,61,1,1,0,1,NULL,NULL,'Audio',NULL,'2',1,1,1779003340231,1000000000000001030,1779003360639,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055915231057678336,10,1,'zh-cn','app-media-vedio','视频','ms-videocam',2055914861174591488,'/vedio',1,62,1,1,0,1,NULL,NULL,'Video',NULL,'2',1,1,1779003362799,1000000000000001030,1779003382221,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055915357742436352,10,1,'zh-cn','app-apps','应用','ms-folder',2055888578361298944,'/app',1,63,1,1,0,1,NULL,NULL,NULL,NULL,'2',1,1,1779003393003,1000000000000001030,1779003415084,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055915455239032832,10,1,'zh-cn','app-calculate','计算器','ms-calculate',2055915357742436352,'/calculate',1,64,1,1,0,1,NULL,NULL,'Calculator',NULL,'2',1,1,1779003416248,1000000000000001030,1779003449619,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055915623686475776,10,1,'zh-cn','app-nodepad','记事','ms-description',2055915357742436352,'/nodepad',1,65,1,1,0,1,NULL,NULL,'Notepad',NULL,'2',1,1,1779003456409,1000000000000001030,1779003481019,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055915753743454208,10,1,'zh-cn','app-gtd','待办','ms-assignment',2055915357742436352,'/gtd',1,66,1,1,0,1,NULL,NULL,'Todo',NULL,'2',1,1,1779003487417,1000000000000001030,1779003521806,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055915979883548672,10,1,'zh-cn','app-calendar','日历','ms-calendar_month',2055915357742436352,'/calendar',1,67,1,1,0,1,NULL,NULL,'Calendar',NULL,'2',1,1,1779003541333,1000000000000001030,1779003567737,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055916115632197632,10,1,'zh-cn','app-download','下载','ms-download',2055915357742436352,'/download',1,68,1,1,0,1,NULL,NULL,'Download',NULL,'2',1,1,1779003573698,1000000000000001030,1779003590586,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055916226558955520,10,1,'zh-cn','app-contacts','通讯','ms-contacts',2055888578361298944,'/contacts',1,69,1,1,0,1,NULL,NULL,NULL,NULL,'2',1,1,1779003600145,1000000000000001030,1779003613293,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055916305294430208,10,1,'zh-cn','app-contacts','联系人','ms-contacts',2055916226558955520,'/contacts',1,70,1,1,0,1,NULL,NULL,'Contacts',NULL,'2',1,1,1779003618917,1000000000000001030,1779003647816,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055916449855311872,10,1,'zh-cn','app-sms','短信','ms-sms',2055916226558955520,'/sms',1,71,1,1,0,1,NULL,NULL,'Sms',NULL,'2',1,1,1779003653383,1000000000000001030,1779003675169,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055916573176238080,10,1,'zh-cn','app-games','游戏','ms-sports_esports',2055888578361298944,'/games',1,72,1,1,0,1,NULL,NULL,NULL,NULL,'2',1,1,1779003682785,1000000000000001030,1779003693808,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055916645943218176,10,1,'zh-cn','app-minesweeper','扫雷','ms-flag',2055916573176238080,'/minesweeper',1,73,1,1,0,1,NULL,NULL,'Minesweeper',NULL,'2',1,1,1779003700134,1000000000000001030,1779003730124,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055916780949475328,10,1,'zh-cn','app-2048','2048','ms-grid_on',2055916573176238080,'/2048',1,74,1,1,0,1,NULL,NULL,'Game2048',NULL,'2',1,1,1779003732322,1000000000000001030,1779003759347,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055916934037377024,10,1,'zh-cn','app-settings','系统工具','ms-settings',2055888578361298944,'/settings',1,75,1,1,0,1,NULL,NULL,NULL,NULL,'2',1,1,1779003768821,1000000000000001030,1779003779896,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055917012345032704,10,1,'zh-cn','app-terminal','终端','ms-terminal',2055916934037377024,'/terminal',1,76,1,1,0,1,NULL,NULL,'Terminal',NULL,'2',1,1,1779003787491,1000000000000001030,1779003813390,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055917146868944896,10,1,'zh-cn','app-message','消息','ms-mail',2055916934037377024,'/message',1,77,1,1,0,1,NULL,NULL,'Message',NULL,'2',1,1,1779003819564,1000000000000001030,1779003840739,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055917258378711040,10,1,'zh-cn','app-device','设备','ms-devices',2055916934037377024,'/device',1,78,1,1,0,1,NULL,NULL,'Device',NULL,'2',1,1,1779003846150,1000000000000001030,1779003872388,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055917397159841792,10,1,'zh-cn','app-client','下载客户端','ms-cloud_download',2055916934037377024,'/client',1,79,1,1,0,1,NULL,NULL,'DownloadClient',NULL,'2',1,1,1779003879238,1000000000000001030,1779003904768,1000000000000001030,1,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[showInDesktop],[showInTaskbar],[width],[height],[resizable],[center]) VALUES (2055889315619278848,10,1,'zh-cn','monitor','大屏幕','',1000000000000000001,'/',1,56,1,1,0,1,NULL,NULL,NULL,NULL,'3',1,1,1778997184077,1000000000000001030,1778997193250,1000000000000001030,0,0,0,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[layout],[width],[height],[resizable],center,[showInDesktop],showInTaskbar) VALUES (2056337666613579776,10,3,'zh-cn','console','工作台','',2055914674431594496,'/cosole',1,79,1,1,0,1,NULL,NULL,NULL,NULL,1,1,1779104079284,1000000000000001030,1779104114019,1000000000000001030,2,0,0,1,0,0,0);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user],[layout],[width],[height],[resizable],center,[showInDesktop],showInTaskbar) VALUES (2056337821358231552,10,3,'zh-cn','monitor','大屏幕','',2055914674431594496,'/monitor',1,80,1,1,0,1,NULL,NULL,NULL,NULL,1,1,1779104116178,1000000000000001030,1779104131822,1000000000000001030,2,0,0,1,0,0,0);

INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,1000000000000001102,null,1,1,1779098813959,1000000000000001030,1779098813959,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055888578361298944,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055889266013245440,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055889958178263040,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055914674431594496,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055914861174591488,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055914991915241472,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055915136400625664,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055915231057678336,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055915357742436352,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055915455239032832,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055915623686475776,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055915753743454208,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055915979883548672,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055916115632197632,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055916226558955520,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055916305294430208,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055916449855311872,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055916573176238080,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055916645943218176,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055916780949475328,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055916934037377024,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055917012345032704,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055917146868944896,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055917258378711040,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2055917397159841792,null,1,1,1779098813962,1000000000000001030,1779098813962,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2056337666613579776,null,1,1,1779098813961,1000000000000001030,1779098813961,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2056337821358231552,null,1,1,1779098813962,1000000000000001030,1779098813962,1000000000000001030);

/*
 * Ver:6
 * Date: 2026-06-03
 */
ALTER TABLE [scm_sys_note] RENAME TO [scm_sys_notes];

INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[width],[height],[resizable],[center],[showInDesktop],[showInTaskbar],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (2062402823894732800,10,1,'zh-cn','app-nas','云空间','ms-cloud',2055888578361298944,'/nas',1,2,1,1,0,1,NULL,NULL,'Nas',NULL,2,0,0,1,0,1,0,1,1,1780550125465,1000000000000001030,1780550164083,1000000000000001030);
INSERT INTO [scm_sys_menu]([id],[client],[types],[lang],[codec],[namec],[icon],[pid],[uri],[layer],[od],[visible],[enabled],[fullpage],[keepAlive],[active],[redirect],[view],[color],[layout],[width],[height],[resizable],[center],[showInDesktop],[showInTaskbar],[row_delete],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (2062186352392409088,10,1,'zh-cn','app-notes','便签','ms-sticky_note_2',2055915357742436352,'/Notes',1,165,1,1,0,1,NULL,NULL,'Notes',NULL,2,0,0,1,0,1,0,1,1,1780498514637,1000000000000001030,1780498563313,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2062402823894732800,null,1,1,1779098813962,1000000000000001030,1779098813962,1000000000000001030);
INSERT INTO [scm_ur_role_auth]([role_id],[od],[auth_id],[api],[types],[row_status],[create_time],[create_user],[update_time],[update_user]) VALUES (1000000000000001030,0,2062186352392409088,null,1,1,1779098813962,1000000000000001030,1779098813962,1000000000000001030);
UPDATE [scm_sys_menu] SET [namec]='记事本', [codec]='app-textpad',[uri]='textpad',[view]='Textpad',[showinDesktop]=0 WHERE [id]='2055915623686475776';
UPDATE [scm_sys_menu] SET [view]='Gtd' WHERE [id]='2055915753743454208';
UPDATE [scm_sys_menu] SET [od]=66 WHERE [id]=2055915979883548672;
UPDATE [scm_sys_menu] SET [od]=67 WHERE [id]=2055916115632197632;
UPDATE [scm_sys_menu] SET [od]=68 WHERE [id]=2062186352392409088;
UPDATE [scm_sys_menu] SET [od]=69 WHERE [id]=2055915753743454208;

/*
 * Ver:7
 * Date: 2026-07-23
 */
ALTER TABLE [scm_sys_menu] RENAME COLUMN  [keepAlive] TO [keep_alive];
ALTER TABLE [scm_sys_menu] RENAME COLUMN  [showInDesktop] TO show_in_desktop;
ALTER TABLE [scm_sys_menu] RENAME COLUMN  [showInTaskbar] TO [show_in_taskbar];

UPDATE [scm_sys_menu] SET [codec]='app-media-video' WHERE [codec]='app-media-vedio';
UPDATE [scm_sys_menu] SET [uri]='/video' WHERE [uri]='/vedio';
UPDATE [scm_sys_menu] SET [codec]='app-calculator' WHERE [codec]='app-calculate';

/*
 * Ver:8
 * Date: 2026-08-25
 */
UPDATE [scm_sys_theme] SET [theme] = replace([theme], '/data/bg/','/data/bg/login/');
UPDATE [scm_sys_menu] SET [od]=56, [icon]='ms-monitor' WHERE [id]=2055889266013245440;

/** 1. 建表 **/
CREATE TABLE [scm_sys_i18n] (
  [id] integer NOT NULL PRIMARY KEY,
  [module] varchar(16) NOT NULL,
  [key] varchar(128) NOT NULL,
  [lang] varchar(8) NOT NULL,
  [value] varchar(256) NOT NULL,
  [row_status] integer NOT NULL,
  [create_time] integer NOT NULL,
  [create_user] integer NOT NULL,
  [update_time] integer NOT NULL,
  [update_user] integer NOT NULL
);
CREATE INDEX [SCM_SYS_I18N_KEY_IDX] ON [scm_sys_i18n] ([key]);

/** 2. 加列 **/
ALTER TABLE [scm_sys_menu] ADD COLUMN [i18n] varchar(128);

/** 3. 为现有菜单生成 key（按 codec 规范化） **/
UPDATE scm_sys_menu
SET i18n = 'menu.' || LOWER(REPLACE(codec, '-', '.')) || '.name'
WHERE i18n IS NULL AND codec IS NOT NULL;

/** 4. 把当前中文 namec 同步到翻译表（默认 zh-cn） **/
INSERT INTO [scm_sys_i18n] ([module], [key], [lang], [value], [row_status], [create_time], [create_user], [update_time], [update_user])
SELECT DISTINCT 'menu', i18n, 'zh-cn', namec, 1, 0, 0, 0, 0
FROM scm_sys_menu
WHERE i18n IS NOT NULL;

/** 5. 最后移除 lang 列 **/
ALTER TABLE scm_sys_menu DROP COLUMN lang;

/** 便签功能完善 */
ALTER TABLE [scm_sys_notes] ADD COLUMN [preview] varchar(32);
ALTER TABLE [scm_sys_notes] ADD COLUMN [row_delete] integer NOT NULL DEFAULT 0;
/* UPDATE [scm_sys_notes] SET [preview] = LEFT([title], 32); */
ALTER TABLE [scm_sys_notes] ADD COLUMN [modify_time] bigint NOT NULL DEFAULT 0;
UPDATE [scm_sys_notes] SET [modify_time] = [update_time];
ALTER TABLE [scm_sys_notes] ADD COLUMN [source] varchar(16);
UPDATE [scm_sys_notes] SET [source] = 'nas';
ALTER TABLE [scm_sys_notes] ADD COLUMN [terminal_id] BIGINT NOT NULL DEFAULT 0;
UPDATE [scm_sys_notes] SET [terminal_id] = 1000000000000000001;
ALTER TABLE [scm_sys_notes] DROP COLUMN [ver];

CREATE TABLE [scm_sys_notes_terminal] (
	[id] integer NOT NULL PRIMARY KEY, 
	[user_id] integer NOT NULL, 
	[sys_id] integer NOT NULL, 
	[terminal_id] integer NOT NULL, 
	[res_id] varchar(64), 
	[modify_time] integer NOT NULL, 
	[os_params] varchar(1024), 
	[row_delete] integer NOT NULL, 
	[row_status] integer NOT NULL, 
	[create_time] integer NOT NULL, 
	[create_user] integer NOT NULL, 
	[update_time] integer NOT NULL, 
	[update_user] integer NOT NULL
);

CREATE TABLE [scm_sys_contacts] (
	[id] integer NOT NULL PRIMARY KEY, 
	[user_id] integer NOT NULL, 
	[name] varchar(256) NOT NULL, 
	[nickname] varchar(64), 
	[first_name] varchar(64), 
	[middle_name] varchar(64), 
	[last_name] varchar(64), 
	[name_prefix] varchar(16), 
	[name_suffix] varchar(16), 
	[company] varchar(128), 
	[department] varchar(128), 
	[title] varchar(128), 
	[website] varchar(512), 
	[photo_uri] varchar(512), 
	[photo_thumb_uri] varchar(512), 
	[phones] varchar(1024), 
	[emails] varchar(1024), 
	[dates] varchar(1024), 
	[addresses] varchar(1024), 
	[im_addresses] varchar(1024), 
	[note] varchar(1024), 
	[source] varchar(16), 
	[terminal_id] integer NOT NULL, 
	[modify_time] integer NOT NULL, 
	[row_delete] integer NOT NULL, 
	[row_status] integer NOT NULL, 
	[create_time] integer NOT NULL, 
	[create_user] integer NOT NULL, 
	[update_time] integer NOT NULL, 
	[update_user] integer NOT NULL
);

CREATE TABLE [scm_sys_contacts_terminal] (
	[id] integer NOT NULL PRIMARY KEY, 
	[user_id] integer NOT NULL, 
	[sys_id] integer NOT NULL, 
	[terminal_id] integer NOT NULL, 
	[res_id] varchar(64), 
	[modify_time] integer NOT NULL, 
	[os_params] varchar(1024), 
	[row_delete] integer NOT NULL, 
	[row_status] integer NOT NULL, 
	[create_time] integer NOT NULL, 
	[create_user] integer NOT NULL, 
	[update_time] integer NOT NULL, 
	[update_user] integer NOT NULL
);

CREATE TABLE [scm_sys_sms] (
	[id] integer NOT NULL PRIMARY KEY, 
	[user_id] integer NOT NULL, 
	[thread_id] integer NOT NULL, 
	[type] integer NOT NULL, 
	[protocol] integer NOT NULL, 
	[address] varchar(64) NOT NULL, 
	[name] varchar(32), 
	[body] varchar(256) NOT NULL, 
	[files] integer NOT NULL, 
	[subject] varchar(128), 
	[color] integer NOT NULL, 
	[date] integer NOT NULL, 
	[delivery_date] integer NOT NULL, 
	[read] integer NOT NULL, 
	[contacts_id] integer NOT NULL, 
	[source] varchar(16), 
	[terminal_id] integer NOT NULL, 
	[res_id] varchar(64), 
	[modify_time] integer NOT NULL, 
	[os_params] varchar(1024), 
	[row_delete] integer NOT NULL, 
	[row_status] integer NOT NULL, 
	[create_time] integer NOT NULL, 
	[create_user] integer NOT NULL, 
	[update_time] integer NOT NULL, 
	[update_user] integer NOT NULL
);

CREATE TABLE [scm_sys_sms_thread] (
	[id] integer NOT NULL PRIMARY KEY, 
	[user_id] integer NOT NULL, 
	[address] varchar(64) NOT NULL, 
	[name] varchar(32), 
	[body] varchar(256), 
	[time] integer NOT NULL, 
	[color] integer NOT NULL, 
	[row_status] integer NOT NULL, 
	[create_time] integer NOT NULL, 
	[create_user] integer NOT NULL, 
	[update_time] integer NOT NULL, 
	[update_user] integer NOT NULL
);

/** 修复API为""的问题 */
UPDATE [scm_ur_role_auth] SET [api] = NULL WHERE [api] = '""';

CREATE TABLE [scm_sys_app_info] (
  [id] INTEGER NOT NULL PRIMARY KEY,
  [types] INTEGER NOT NULL,
  [code] varchar(16) NOT NULL,
  [name] varchar(32) NOT NULL,
  [slogan] varchar(64) NULL,
  [project] varchar(128) NULL,
  [homepage] varchar(128) NULL,
  [helppage] varchar(128) NULL,
  [content] varchar(256) NULL,
  [email] varchar(64) NULL,
  [qchat] varchar(64) NULL,
  [row_status] INTEGER NOT NULL,
  [create_time] INTEGER NOT NULL,
  [create_user] INTEGER NOT NULL,
  [update_time] INTEGER NOT NULL,
  [update_user] INTEGER NOT NULL
);

CREATE TABLE [scm_sys_ver_info] (
  [id] INTEGER NOT NULL PRIMARY KEY,
  [major] INTEGER NOT NULL,
  [minor] INTEGER NOT NULL,
  [patch] INTEGER NOT NULL,
  [build] INTEGER NOT NULL,
  [ver_info] varchar(64) NOT NULL,
  [ver_code] varchar(64) NOT NULL,
  [ver_date] varchar(64) NOT NULL,
  [phase] INTEGER NOT NULL,
  [forced] INTEGER NOT NULL,
  [current] INTEGER NOT NULL,
  [url] varchar(512) NULL,
  [size] INTEGER NOT NULL,
  [hash] varchar(128) NULL,
  [remark] varchar(2048) NULL,
  [ver_min] varchar(64) NULL,
  [ver_max] varchar(64) NULL,
  [file] varchar(128) NULL,
  [handle] INTEGER NOT NULL,
  [result] INTEGER NOT NULL,
  [row_status] INTEGER NOT NULL,
  [create_time] INTEGER NOT NULL,
  [create_user] INTEGER NOT NULL,
  [update_time] INTEGER NOT NULL,
  [update_user] INTEGER NOT NULL
);

/*
 * Ver:9
 * Date: 2026-09-05
 */
ALTER TABLE [scm_gtd_header] ADD COLUMN [terminal_id] bigint NOT NULL DEFAULT 0;
ALTER TABLE [scm_gtd_header] ADD COLUMN [modify_time] bigint NOT NULL DEFAULT 0;


/*
 * Ver:10
 * Date: 2026-09-14
 */
ALTER TABLE [scm_gtd_header] ADD COLUMN [sync_time] bigint NOT NULL DEFAULT 0;
UPDATE [scm_gtd_header] set [sync_time] = [update_time];

ALTER TABLE [scm_sys_calllog] ADD COLUMN [row_delete] tinyint NOT NULL DEFAULT 0;
ALTER TABLE [scm_sys_calllog] ADD COLUMN [modify_time] bigint NOT NULL DEFAULT 0;
ALTER TABLE [scm_sys_calllog] ADD COLUMN [sync_time] bigint NOT NULL DEFAULT 0;

ALTER TABLE [scm_sys_contacts] ADD COLUMN [sync_time] bigint NOT NULL DEFAULT 0;
UPDATE [scm_sys_contacts] set [sync_time] = [update_time];
ALTER TABLE [scm_sys_contacts_terminal] RENAME COLUMN [modify_time] TO [sync_time];

ALTER TABLE [scm_sys_notes] ADD COLUMN [sync_time] bigint NOT NULL DEFAULT 0;
UPDATE [scm_sys_notes] set [sync_time] = [update_time];
ALTER TABLE [scm_sys_notes_terminal] RENAME COLUMN [modify_time] TO [sync_time];

ALTER TABLE [scm_sys_sms] ADD COLUMN [sync_time] bigint NOT NULL DEFAULT 0;
UPDATE [scm_sys_sms] set [sync_time] = [update_time];


/*
 * Ver:11
 * Date: 2026-12-04
 */
ALTER TABLE [scm_gtd_header] RENAME COLUMN [priority] TO [criticality];
ALTER TABLE [scm_gtd_header] ADD COLUMN [priority] tinyint NOT NULL DEFAULT 0;
UPDATE [scm_gtd_header] set [priority] = 2;

ALTER TABLE [scm_gtd_detail] RENAME COLUMN [priority] TO [criticality];
ALTER TABLE [scm_gtd_detail] ADD COLUMN [priority] tinyint NOT NULL DEFAULT 0;
UPDATE [scm_gtd_detail] set [priority] = 2;

/*
 * Ver:13
 * Date: 2026-12-20
 */
/** 服务端实例标识：单例行，server_id 由启动时 C# 生成回填 */
CREATE TABLE [scm_server] (
  [id] INTEGER NOT NULL PRIMARY KEY,
  [server_id] varchar(32) NULL,
  [row_status] INTEGER NOT NULL,
  [create_time] INTEGER NOT NULL,
  [create_user] INTEGER NOT NULL,
  [update_time] INTEGER NOT NULL,
  [update_user] INTEGER NOT NULL
);
/*
 * Ver:14
 * Date: 2026-12-29
 */
/** 便签目录主档：归属 Scm.Net 框架，跨设备同步目录名与颜色 */
CREATE TABLE IF NOT EXISTS [scm_sys_notes_cat] (
  [id] INTEGER NOT NULL PRIMARY KEY,
  [row_status] INTEGER NOT NULL DEFAULT 1,
  [create_time] INTEGER NOT NULL DEFAULT 0,
  [create_user] INTEGER NOT NULL DEFAULT 0,
  [update_time] INTEGER NOT NULL DEFAULT 0,
  [update_user] INTEGER NOT NULL DEFAULT 0,
  [namec] varchar(64) NOT NULL DEFAULT '',
  [color] varchar(16) NULL,
  [od] INTEGER NOT NULL DEFAULT 0,
  [modify_time] bigint NOT NULL DEFAULT 0,
  [terminal_id] BIGINT NOT NULL DEFAULT 0,
  [row_delete] INTEGER NOT NULL DEFAULT 0,
  [sync_time] bigint NOT NULL DEFAULT 0
);
CREATE INDEX IF NOT EXISTS [IDX_scm_sys_notes_cat_sync_time] ON [scm_sys_notes_cat] ([sync_time]);
CREATE INDEX IF NOT EXISTS [IDX_scm_sys_notes_cat_id] ON [scm_sys_notes] ([cat_id]);

/** 来源系统真实 ID 统一命名为 source_id（与客户端 sourceId 对齐） */
ALTER TABLE [scm_sys_notes_terminal] RENAME COLUMN [res_id] TO [source_id];
ALTER TABLE [scm_sys_contacts_terminal] RENAME COLUMN [res_id] TO [source_id];
ALTER TABLE [scm_sys_sms] RENAME COLUMN [res_id] TO [source_id];

/*
 * Ver:15
 * Date: 2026-12-29
 */
/** 便签目录名按用户唯一：合并存量同名目录，保留 id 最小的一条并把其下便签 cat_id 归到保留目录 */
UPDATE [scm_sys_notes]
SET [cat_id] = (
  SELECT MIN(k.[id]) FROM [scm_sys_notes_cat] k
  WHERE k.[user_id] = (SELECT d.[user_id] FROM [scm_sys_notes_cat] d WHERE d.[id] = [scm_sys_notes].[cat_id])
    AND k.[namec] = (SELECT d.[namec] FROM [scm_sys_notes_cat] d WHERE d.[id] = [scm_sys_notes].[cat_id])
    AND k.[row_delete] = 0
),
[sync_time] = CAST(strftime('%s', 'now') AS INTEGER) * 1000
WHERE [cat_id] IN (
  SELECT d.[id] FROM [scm_sys_notes_cat] d
  WHERE d.[row_delete] = 0
    AND d.[id] > (
      SELECT MIN(k.[id]) FROM [scm_sys_notes_cat] k
      WHERE k.[user_id] = d.[user_id] AND k.[namec] = d.[namec] AND k.[row_delete] = 0
    )
);
UPDATE [scm_sys_notes_cat]
SET [row_delete] = 1,
    [sync_time] = CAST(strftime('%s', 'now') AS INTEGER) * 1000
WHERE [row_delete] = 0
  AND [id] > (
    SELECT MIN(k.[id]) FROM [scm_sys_notes_cat] k
    WHERE k.[user_id] = [scm_sys_notes_cat].[user_id]
      AND k.[namec] = [scm_sys_notes_cat].[namec] AND k.[row_delete] = 0
  );
CREATE UNIQUE INDEX IF NOT EXISTS [IDX_scm_sys_notes_cat_user_name] ON [scm_sys_notes_cat] ([user_id], [namec]) WHERE [row_delete] = 0;
