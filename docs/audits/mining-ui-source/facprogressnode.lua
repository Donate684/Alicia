local UIWidgetBase = require_ex('Common/Core/UIWidgetBase')

---@class FacProgressNode:UIWidgetBase|[global UIWidgetBase]
---@field m_fillFullWidth number
---@field m_totalProgress number
---@field m_textColor string
---@field _OnFirstTimeInit fun(self:FacProgressNode)
---@field InitFacProgressNode fun(self:FacProgressNode, productionTime:number, totalProgress:number, textColor:string)
---@field UpdateProgress fun(self:FacProgressNode, curProgress:number)
FacProgressNode = HL.Class('FacProgressNode', UIWidgetBase)

-- 为了防止拿来做初始Cell的节点自动注册一堆消息，所以把一些一次性初始化放到函数里，真正调用 Init 时再尝试调用
---@param self FacProgressNode
---@return void
FacProgressNode._OnFirstTimeInit = HL.Override() << function(self)
    -- todo
end


---@type number
FacProgressNode.m_fillFullWidth = HL.Field(HL.Number) << -1

---@type number
FacProgressNode.m_totalProgress = HL.Field(HL.Number) << -1

---@type string
FacProgressNode.m_textColor = HL.Field(HL.String) << ""

---@param self FacProgressNode
---@param productionTime number
---@param totalProgress number
---@return void


-- TODO 回收站暂时不做，它的进度条先不迭
---@param self FacProgressNode
---@param productionTime number
---@param totalProgress number
---@param textColor string
---@return void
FacProgressNode.InitFacProgressNode = HL.Method(HL.Number, HL.Number, HL.Opt(HL.String)) << function(self, productionTime, totalProgress, textColor)
    LayoutRebuilder.ForceRebuildLayoutImmediate(self.view.progressFill.rectTransform)

    self:_FirstTimeInit()

    self.m_fillFullWidth = self.view.rectTransform.rect.width
    self.m_totalProgress = totalProgress
    self.m_textColor = textColor or ""

    local roundingTime = math.ceil(productionTime)
    if productionTime < 0 or totalProgress < 0 or isInvalidNumber(roundingTime) then
        -- Or Toggle Empty Node
        self.view.progressText.text = "--"
    else
        if string.isEmpty(self.m_textColor) then
            self.view.progressText.text = string.format("%ds", roundingTime)
        else
            self.view.progressText.text = string.format("<color=#%s>%ds</color>", self.m_textColor, roundingTime)
        end
    end

    self:UpdateProgress(0)
end

---@param self FacProgressNode
---@param curProgress number
---@return void
FacProgressNode.UpdateProgress = HL.Method(HL.Number) << function(self, curProgress)
    if self.m_totalProgress <= 0 then
        self.view.progressFill.rectTransform.offsetMax = Vector2(-self.m_fillFullWidth, self.view.progressFill.rectTransform.offsetMax.y)
        return
    end

    local percent = curProgress / self.m_totalProgress
    local xOffset = self.m_fillFullWidth *  (1 - percent)
    self.view.progressFill.rectTransform.offsetMax = Vector2(-xOffset, self.view.progressFill.rectTransform.offsetMax.y)
end

HL.Commit(FacProgressNode)
return FacProgressNode
