-- Ultrawide Fix 0.1.3: resolution menu addon
local set = {}
set.name = "Ultrawide"
set.setName = "Ultrawide"
set.descriptionFilenameOverride = ""
set.logicalName = "<Ultrawide>"
set.logicalDestination = "<>"
set.priority = 110
set.localDir = _currentDirectory
set.enableMode = "constant"
set.version = "UltrawideFix-0.1.3"
set.descriptionPriority = 0
set.gameDataName = "Ultrawide Game Data"
set.gameDataPriority = 0
set.gameDataEnableMode = "constant"
set.localDirIncludeBase = false
set.localDirRecurse = false
set.gameDataArchives = {_currentDirectory .. "Fables_pc_Ultrawide_ar_all.ttarch2"}
RegisterSetDescription(set)
