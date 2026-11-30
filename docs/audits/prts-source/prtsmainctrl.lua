
local uiCtrl = require_ex('UI/Panels/Base/UICtrl')
local PANEL_ID = PanelId.PRTSMain
---@class PRTSMainCtrl:UICtrl
---@field s_messages table
---@field OnCreate fun(self:PRTSMainCtrl, arg:any)
---@field _CloseWithAnimation fun(self:PRTSMainCtrl)
PRTSMainCtrl = HL.Class('PRTSMainCtrl', uiCtrl.UICtrl)

-- [消息名] = {函数名, 是否为前台消息}
-- 前台消息只有在面板打开时才会触发
-- 后台消息必须是静态函数

---@type table
PRTSMainCtrl.s_messages = HL.StaticField(HL.Table) << {
    --[MessageConst.] = { '', true },
}

-- UI 打开时调用，在 UIModel:InitModel 之后执行
---@param self PRTSMainCtrl
---@param arg any
---@return void
PRTSMainCtrl.OnCreate = HL.Override(HL.Any) << function(self, arg)
    self.view.closeBtn.onClick:AddListener(function()
        self:_CloseWithAnimation()
    end)
    self.view.recordCell.redDot:InitRedDot("PRTSRecord")
    self.view.recordCell.openBtn.onClick:AddListener(function()
        UIManager:AutoOpen(PanelId.PRTSRecord)
    end)
    self.view.documentCell.redDot:InitRedDot("PRTSDocument")
    self.view.documentCell.openBtn.onClick:AddListener(function()
        UIManager:AutoOpen(PanelId.PRTSDocument)
    end)
    self.view.multimediaCell.redDot:InitRedDot("PRTSMultimedia")
    self.view.multimediaCell.openBtn.onClick:AddListener(function()
        UIManager:AutoOpen(PanelId.PRTSMultimedia)
    end)
end

---@param self PRTSMainCtrl
---@return void
PRTSMainCtrl._CloseWithAnimation = HL.Method() << function(self)
    self:PlayAnimationOutWithCallback(function()
        self:Close()
    end)
end

--PRTSMainCtrl.OnShow = HL.Override() << function(self)
--end
--PRTSMainCtrl.OnHide = HL.Override() << function(self)
--end
--PRTSMainCtrl.OnClose = HL.Override() << function(self)
--end

--PRTSMainCtrl.XXX = HL.Method() << function(self)
--end

HL.Commit(PRTSMainCtrl)
