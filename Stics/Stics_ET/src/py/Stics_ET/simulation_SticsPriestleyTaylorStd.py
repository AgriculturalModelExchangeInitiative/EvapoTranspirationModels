from . import SticsPriestleyTaylorStdComponent
import pandas as pd
import os

def simulation(datafile, vardata, params, init):
    rep = os.path.dirname(datafile)
    out = os.path.join(rep, 'output.csv')
    df = pd.read_csv(datafile, sep = ";")

    # inputs values
    t_netRadiation = df[vardata.loc[vardata["Variables"]=="netRadiation","Data columns"].iloc[0]].to_list()
    t_slopeVapourPressure = df[vardata.loc[vardata["Variables"]=="slopeVapourPressure","Data columns"].iloc[0]].to_list()

    #parameters
    latentHeat = params.loc[params["name"]=="latentHeat", "value"].iloc[0]
    alphaPT = params.loc[params["name"]=="alphaPT", "value"].iloc[0]

    #initialization

    #outputs
    output_names = ["netRadiationEquivalentEvaporation","psychrometricConstant","equilibriumEvaporation","potentialEvapotranspiration"]

    df_out = pd.DataFrame(columns = output_names)
    for i in range(0,len(df.index)-1):
        netRadiation = t_netRadiation[i]
        slopeVapourPressure = t_slopeVapourPressure[i]
        netRadiationEquivalentEvaporation,psychrometricConstant,equilibriumEvaporation,potentialEvapotranspiration= SticsPriestleyTaylorStdComponent.model_sticspriestleytaylorstd(netRadiation,latentHeat,slopeVapourPressure,alphaPT)

        df_out.loc[i] = [netRadiationEquivalentEvaporation,psychrometricConstant,equilibriumEvaporation,potentialEvapotranspiration]
    df_out.insert(0, 'date', pd.to_datetime(df.year*10000 + df.month*100 + df.day, format='%Y%m%d'), True)
    df_out.set_index("date", inplace=True)
    df_out.to_csv(out, sep=";")
    return df_out