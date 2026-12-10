#%%CyML Model End%%

def equilibrium_from_intermediates(float slope,
         float psychrometric_constant,
         float net_radiation):
    cdef float res_cyml 
    res_cyml=slope / (slope + psychrometric_constant) * net_radiation
    return res_cyml
