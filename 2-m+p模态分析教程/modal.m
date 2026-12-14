function [m,c,k] = modal(f,damping,u)
%{
功能：
    模态参数计算
输入：
    f：有阻尼固有频率
    damping：阻尼比
    u：留数虚部值（正的）（留数实部没有用到）
    输入可以是矢量
%} 

wd = f*2*pi;               % 有阻尼固有角频率
wn = wd./sqrt(1-damping.^2); % 无阻尼固有角频率
m = 1./(2*u.*wn);
k = wn.^2.*m;
c = 2*damping.*sqrt(m.*k);

end