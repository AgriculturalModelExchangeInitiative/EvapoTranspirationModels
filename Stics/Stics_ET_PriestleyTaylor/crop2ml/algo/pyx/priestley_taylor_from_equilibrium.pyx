#%%CyML Model End%%

def priestley_taylor_from_equilibrium(float equilibrium_evaporation,
         float alpha_pt):
    cdef float res_cyml 
    res_cyml=max(equilibrium_evaporation * alpha_pt, 0.0)
    return res_cyml
