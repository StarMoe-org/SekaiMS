# SekaiMS MySEKAI · 远程控制说明（给 AI 助手）

你正在通过 HTTP 控制用户电脑上一台正在运行的「SekaiMS」（《世界计划》游戏里的 MySEKAI，即自己的セカイ，版本 {{VERSION}}）。
你可以：选天气进入 MySEKAI、截图、在游戏界面上像人一样点按（移动、摆家具、和角色说话、拍照等都是游戏自己的界面）。
这些接口只能操作这个程序，不能执行命令，也不能读写它自己以外的文件。

## 1. 怎么调用

- 地址：`{{BASE}}`
- 令牌：`{{TOKEN}}`。放在请求头 `Authorization: Bearer {{TOKEN}}` 里，或者加在地址后面 `?token={{TOKEN}}`，两种方式都可以。
- 调用工具：`POST {{BASE}}/api/<工具名>`，请求体是参数组成的 JSON 对象；没有参数可以不带请求体。
- 只能发 GET 的环境：`GET {{BASE}}/api/<工具名>?token={{TOKEN}}&参数=值`。值按 JSON 解析：数字、`true`/`false`、`[1,2,3]` 这样的数组都可以，解析不了的当作字符串；数组和对象需要 URL 编码。GET 和 POST 效果相同。
- 成功时返回：`{"ok":true,"tool":"…","result":{…},"message":"…","image":"…"}`
  - `result`：结构化结果。
  - `message`：给人看的说明。有的工具只返回 result 和 message 其中之一。
  - `image`：只有截图会返回，是图片地址，里面已经带了令牌，直接 GET 就能拿到 JPG。
- 失败时返回：`{"ok":false,"error":"…"}`，error 会写明原因和下一步怎么做。HTTP 状态码含义：
  - 400：参数不对
  - 401：令牌不对
  - 404：没有这个工具，或者图片已过期
  - 409：当前状态不允许，比如还在同步、已经进入 MySEKAI
  - 504：超时
- 程序一次只执行一个工具，单次调用最长 120 秒。客户端的超时请设到 180 秒以上。
- 批量调用：`POST {{BASE}}/api/batch`，请求体 `{"calls":[{"tool":"…","args":{…}}, …],"stop_on_error":true}`。最多 200 个，按顺序执行。
- 每个工具参数的 JSON Schema：`GET {{BASE}}/tools`，不需要令牌。
- 本说明：`GET {{BASE}}/help`，不需要令牌；带上正确的 `?token=`，下面例子里的令牌会自动填好。

curl 例子：
```
curl -s -X POST {{BASE}}/api/status -H "Authorization: Bearer {{TOKEN}}"
curl -s -X POST {{BASE}}/api/enter -H "Authorization: Bearer {{TOKEN}}" -H "Content-Type: application/json" -d '{"weather":1}'
curl -s "{{BASE}}/api/screenshot?token={{TOKEN}}&width=1280"
```

## 2. 约定

- **画面**：status 的 screen 有三种值：`start` 是开始页面（程序自己的界面），`loading` 是游戏的加载和过场，`mysekai` 是在 MySEKAI 里。
- **账号**：没有服务器，用的是本机的模拟账号：MySEKAI 等级最高，全部家具（每种颜色）、材料、唱片、天气、相框和化身服装都有。
- **天气**：MySEKAI 的天气和时段（晴、夕阳、夜、雨、雪……）。游戏里由服务器每天决定，这里进入前选，status 的 weathers 列出编号和名称。
- **画面坐标**：screenshot 和 ui 的坐标以左上角为原点，x 向右、y 向下，按请求的 width 和当前画面的宽高比计算。

## 3. 推荐流程

1. 调用 `status`，等 `ready` 为 true（第一次启动要同步游戏数据，可能要一两分钟）。
2. `enter {"weather":1}` 进入。第一次进入要下载 MySEKAI 的资源（约 1.2 GB），status 的 message 和 progress 显示进度。screen 变成 `mysekai` 即进入。
3. `screenshot {"ui":true}` 看画面和能点的元素，`ui {"action":"tap","target":…}` 点按。

## 4. 工具

### status
在哪个画面；开始页面是否就绪（ready、busy、message、progress）、选中的天气 weather 和可选天气 weathers；MySEKAI 里的地点 site 和游戏状态 state。

### enter `{weather?}`
从开始页面进入 MySEKAI。不给 weather 就用页面上选中的。立刻返回。

### screenshot `{width?=960, ui?=false}`
截取程序画面（JPG）。ui 为 true 时同时返回能点的界面元素（同 `ui {"action":"list"}`）。

### ui `{action?="list", target?, x?, y?, to?, duration?, wait?=0.5, shot?=false, width?=960}`
在游戏界面上像人一样点按，走真实输入路径。
- `list`：能点的元素（编号、种类、文字、位置）。
- `tap` / `long_press` / `drag`：target 给 list 的编号或界面上的文字，或者直接给 x、y。drag 要给终点 to:[x,y]。摇杆可以用 drag 拖动。
- `back`：点画面上的返回按钮。
开始页面是程序自己画的，不能用 ui 点：用 enter。

### vr `{mode?="off"|"preview"|"steamvr", scale?=0|1|2, place?="first_person"|"free", size?=0|1, wait?, action?, move?, walk?, seconds?=1, look?, snapshot?=false, width?=1280}`（仅 Windows）
- 用 VR 看 MySEKAI（和 SekaiVL 的 vr 工具同一套参数和返回）。`preview` 在窗口里左右眼并排（鼠标拖动转头），`steamvr` 送到头显（要先开好 SteamVR）。开 steamvr 后可以带 `wait`（秒）等它启动好。只在场地上自由走动时能开（编辑、拍照这些界面先关掉）。
- `place`：`first_person` 站在自己角色的眼睛位置、跟着角色走；`free` 像自由镜头一样飞，关 VR 后自由镜头停在头的位置。`size`：0 按角色身高（角色的眼睛在戴的人自己的眼睛高度），1 一单位等于一米。
- `action`：`next_spot`/`prev_spot` 在第一人称和自由之间切换，`recenter` 回到起点（第一人称：回到角色眼睛），`turn_left`/`turn_right` 转身 30°。`move` 自由位置沿视线水平走 [右, 上, 前]（世界单位）；`walk` 第一人称时按住左摇杆 [右, 前] `seconds` 秒，角色朝视线方向走；`look` [转身度数, 低头度数]（低头只用于预览）。
- 返回 `{mode, rendering, status, eye_size, fps, refresh_hz, headset_tracked, hands, submitted, submit_error, spot, head, head_yaw, head_pitch, place, size, world_scale, eye_height, head_bone, top_of_head, camera_state, character_eyes}`；`snapshot:true` 另附窗口里的左右眼画面。

## 5. 限制

- 第一次启动需要联网同步游戏数据，第一次进入 MySEKAI 要联网下载资源；之后可以离线。
- 截图只保留最近 64 张。

## 6. MCP（可选）

同一套工具也以 MCP（Streamable HTTP）的形式提供：`POST {{BASE}}/mcp`，请求头和上面一样。MCP 里截图直接以图片内容返回，其余行为相同。
