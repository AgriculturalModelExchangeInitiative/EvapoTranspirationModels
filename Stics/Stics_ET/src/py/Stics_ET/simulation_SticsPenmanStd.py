from . import SticsPenmanStdComponent
import pandas as pd
import os

def simulation(datafile, vardata, params, init):
    rep = os.path.dirname(datafile)
    out = os.path.join(rep, 'output.csv')
    df = pd.read_csv(datafile, sep = ";")

    # inputs values
    t_netRadiation = df[vardata.loc[vardata["Variables"]=="netRadiation","Data columns"].iloc[0]].to_list()
    t_slopeVapourPressure = df[vardata.loc[vardata["Variables"]=="slopeVapourPressure","Data columns"].iloc[0]].to_list()
    t_saturationDeficit = df[vardata.loc[vardata["Variables"]=="saturationDeficit","Data columns"].iloc[0]].to_list()
    t_windSpeed = df[vardata.loc[vardata["Variables"]=="windSpeed","Data columns"].iloc[0]].to_list()

    #parameters
    latentHeat = params.loc[params["name"]=="latentHeat", "value"].iloc[0]

    #initialization

    #outputs
    output_names = ["psychrometricConstant","potentialEvapotranspiration"]

    df_out = pd.DataFrame(columns = output_names)
    for i in range(0,len(df.index)-1):
        netRadiation = t_netRadiation[i]
        slopeVapourPressure = t_slopeVapourPressure[i]
        saturationDeficit = t_saturationDeficit[i]
        windSpeed = t_windSpeed[i]
        psychrometricConstant,potentialEvapotranspiration= SticsPenmanStdComponent.model_sticspenmanstd(latentHeat,netRadiation,slopeVapourPressure,saturationDeficit,windSpeed)

        df_out.loc[i] = [psychrometricConstant,potentialEvapotranspiration]
    df_out.insert(0, 'date', pd.to_datetime(df.year*10000 + df.month*100 + df.day, format='%Y%m%d'), True)
    df_out.set_index("date", inplace=True)
    df_out.to_csv(out, sep=";")
    return df_out