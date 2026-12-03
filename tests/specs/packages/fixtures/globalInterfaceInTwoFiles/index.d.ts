import "./events";
import { Child } from "./scene";
export interface Box<C extends Child> extends Mixins.Box<C> { size: number }
