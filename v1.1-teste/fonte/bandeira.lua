-- Gravity Circuit PT-BR 1.1. Desenho exclusivo deste item do menu.
-- Cada caractere equivale a um pixel do jogo. Os cantos são transparentes.
local gcPtBR
do
  local pixels = {
    ".kkkkkkkkkkkkkkkkkkkkkk.",
    "kwwwwwwwwwwwwwwwwwwwwwwk",
    "kwggggggggggggggggggggwk",
    "kwgggggggggyygggggggggwk",
    "kwgggggggyyyyyygggggggwk",
    "kwgggggyyybbbbyyygggggwk",
    "kwgggyyyybbbbbbyyyygggwk",
    "kwgyyyyyywwwbbbyyyyyygwk",
    "kwgyyyyyybbbwwwyyyyyygwk",
    "kwgggyyyybbbbbbyyyygggwk",
    "kwgggggyyybbbbyyygggggwk",
    "kwgggggggyyyyyygggggggwk",
    "kwgggggggggyygggggggggwk",
    "kwggggggggggggggggggggwk",
    "kwwwwwwwwwwwwwwwwwwwwwwk",
    ".kkkkkkkkkkkkkkkkkkkkkk.",
  }
  local palette = {
    k={30,14,38}, w={255,248,226}, g={0,154,79}, y={255,216,38}, b={25,52,136}
  }
  local rows = {}
  for y,line in ipairs(pixels) do
    local x=1
    while x <= #line do
      local key = line:sub(x,x)
      local last = x
      while line:sub(last+1,last+1)==key do last=last+1 end
      if palette[key] then
        local color=palette[key]
        rows[#rows+1]={x-1,y-1,last-x+1,color[1]/255,color[2]/255,color[3]/255}
      end
      x=last+1
    end
  end
  local function paint(g,x,y,alpha)
    if g.setShader then g.setShader() end
    for _,run in ipairs(rows) do
      g.setColor(run[4],run[5],run[6],alpha)
      g.rectangle("fill",x+run[1],y+run[2],run[3],1)
    end
  end
  local function flag(x,y)
    local g=love and love.graphics
    if not (g and g.rectangle and g.push and g.pop and g.getColor) then return false end
    local _,_,_,alpha=g.getColor()
    -- Compensar os deslocamentos 14 e 2 da entrada da tradução 1.0.
    -- Alinhar a grade ao centro, sem mudar a escala, o recorte nem o deslocamento do menu.
    g.push("all")
    local ok=pcall(paint,g,math.floor(x+14.5)-12,math.floor(y-1.5)-8,alpha or 1)
    g.pop()
    return ok
  end
  local function target(...)
    local n=select("#",...)
    local text
    for i=1,n do
      local arg=select(i,...)
      if type(arg)=="table" then arg=rawget(arg,1) end
      if arg=="PT-BR" or (type(arg)=="string" and arg:find("PT-BR",1,true)
          and arg:gsub("%b{}",""):match("^%s*PT%-BR%s*$")) then
        text=i
        break
      end
    end
    if not text then return false end
    -- Não confundir posição antes do rótulo com escala e opacidade após ele.
    if text>2 then
      local x,y=select(text-2,...)
      if type(x)=="number" and type(y)=="number" then return flag(x,y) end
    end
    -- Algumas rotinas recebem a fonte antes de x e y.
    for i=text+1,n-1 do
      local x,y=select(i,...)
      if type(x)=="number" and type(y)=="number" then return flag(x,y) end
    end
    return false
  end
  -- A cópia do menu usa estes adaptadores locais. Nenhuma função global é trocada.
  local bindings=setmetatable({}, {__mode="kv"})
  gcPtBR=function(owner)
    local link=bindings[owner]
    if link then return link end
    link=setmetatable({}, {__index=function(self,method)
      local function invoke(first,...)
        local ok,drew=pcall(target,first,...)
        if ok and drew then return end
        if first==self then return owner[method](owner,...) end
        return owner[method](first,...)
      end
      rawset(self,method,invoke)
      return invoke
    end})
    bindings[owner]=link
    return link
  end
end
