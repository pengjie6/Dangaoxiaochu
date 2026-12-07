mergeInto(LibraryManager.library, {
  // 直连容器的 tt.navigateToScene，绕过 TTSDK 的容器版本判定。
  // 返回值：1 = 已发起调用（结果通过 TTSidebar_GetState 取），0 = 当前环境没有该接口
  TTSidebar_Navigate: function () {
    var g = (typeof globalThis !== 'undefined') ? globalThis : window;
    try {
      g.__ttSidebarState = 0;
      g.__ttSidebarMsg = '';
      if (typeof tt === 'undefined' || !tt || typeof tt.navigateToScene !== 'function') {
        g.__ttSidebarState = -2;
        g.__ttSidebarMsg = 'tt.navigateToScene 不存在（typeof tt = ' + (typeof tt) + '）';
        console.warn('[侧边栏][JS] ' + g.__ttSidebarMsg);
        return 0;
      }
      tt.navigateToScene({
        scene: 'sidebar',
        success: function (res) {
          g.__ttSidebarState = 1;
          g.__ttSidebarMsg = '';
          console.log('[侧边栏][JS] success ' + JSON.stringify(res || {}));
        },
        fail: function (err) {
          g.__ttSidebarState = -1;
          g.__ttSidebarMsg = err ? (err.errMsg || JSON.stringify(err)) : 'fail 无错误信息';
          console.error('[侧边栏][JS] fail ' + g.__ttSidebarMsg);
        },
        complete: function () {
          console.log('[侧边栏][JS] complete');
        }
      });
      return 1;
    } catch (e) {
      g.__ttSidebarState = -3;
      g.__ttSidebarMsg = (e && e.message) ? e.message : String(e);
      console.error('[侧边栏][JS] 异常 ' + g.__ttSidebarMsg);
      return 0;
    }
  },
  // 0 = 等待中，1 = 成功，<0 = 失败（见 TTSidebar_GetMessage）
  TTSidebar_GetState: function () {
    var g = (typeof globalThis !== 'undefined') ? globalThis : window;
    return (g.__ttSidebarState === undefined) ? -99 : g.__ttSidebarState;
  },
  TTSidebar_GetMessage: function () {
    var g = (typeof globalThis !== 'undefined') ? globalThis : window;
    var s = g.__ttSidebarMsg || '';
    var size = lengthBytesUTF8(s) + 1;
    var buf = _malloc(size);
    stringToUTF8(s, buf, size);
    return buf;
  }
});
