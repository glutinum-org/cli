export interface ProvidedActor { src: string }
export type Spawner<TActor extends ProvidedActor> = TActor['src'] extends 'fixed' ? (logic: TActor) => void : <TLogic>(src: TLogic) => TLogic extends Promise<infer Output> ? Output : TLogic;
export interface AssignArgs<TActor extends ProvidedActor> { spawn: Spawner<TActor> }
