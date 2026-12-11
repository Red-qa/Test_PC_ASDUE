$inst = Get-ChildItem -Path C:\Test -Recurse -Include *.msi | Where-Object -FilterScript {($_.Name.Contains("PC_DCS_OPCv5.0_x64"))}
msiexec.exe /i $inst /passive
Wait-Event -Timeout 240