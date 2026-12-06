#%%CyML Model End%%

def tvar(float temperature):
    cdef float res_cyml 
    res_cyml=6.1070 * pow((1.0 + (sqrt(2.0) * sin(temperature / 3.0 * (3.14159265 / 180.0)))), 8.827)
    return res_cyml
