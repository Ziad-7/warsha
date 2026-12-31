from pathlib import Path
import numpy as np
from scipy.io import wavfile
from scipy.signal import resample_poly
root=Path(__file__).resolve().parents[1]
dest=root/'Assets/Resources'
dest.mkdir(exist_ok=True)
samples=[]
for n in ['Street','Garden','Cyber','Motor','Stadium']:
 rate,x=wavfile.read(root/'Logs/Sound'/(n+'.wav'))
 x=x.astype(float)
 if x.ndim>1:x=x.mean(axis=1)
 x=resample_poly(x,24000,rate)
 x-=np.mean(x)
 levels=np.array([np.std(b) for b in np.array_split(x,len(x)//2400)])
 good=np.where(levels>np.max(levels)*.055)[0]
 x=x[good[0]*2400:(good[-1]+1)*2400]
 cut=min(len(x)//5,32000)
 t=np.linspace(0,np.pi/2,cut)
 x=np.r_[x[cut:-cut],x[-cut:]*np.cos(t)+x[:cut]*np.sin(t)]
 x=np.tanh(.11*x/np.std(x))
 print(n,round(len(x)/24000,1),np.std(x))
 wavfile.write(dest/(n+'.wav'),24000,(x*31000).astype('int16'))
 samples.append(x[:36000])
wavfile.write(root/'Logs/samples.wav',24000,(np.concatenate(samples)*31000).astype('int16'))
